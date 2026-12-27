using System.Net;
using Lafebe.Demo;
using Lafebe.Village;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.JSInterop;

namespace Lafebe.Tests;

/// <summary>A model that puts into words what a villager tells. It is always a fake one.</summary>
public class ClaimVoiceTests
{
    private static readonly Wording Turkish = FixedWording.Turkish;
    private static readonly Wording English = FixedWording.English;

    /// <summary>Answers when it is told to, and writes down what it was asked.</summary>
    private sealed class FakeModel : IChatModel
    {
        private readonly Func<string, Task<string>> _voice;
        public FakeModel(Func<string, Task<string>>? voice = null) => _voice = voice ?? (message => Task.FromResult(FreeTalkTests.Told(message)!));
        public List<(string Instructions, string Message, CancellationToken Cancel)> Requests { get; } = new();

        public Task<string> Complete(string instructions, string message, CancellationToken cancel)
        {
            Requests.Add((instructions, message, cancel));
            return instructions.StartsWith("You sort sentences") ? Task.FromResult("{\"act\":\"ask\",\"about\":\"A\"}") : _voice(message);
        }
    }

    private static (StoryPlayer Player, FreeTalk Talk) With(IChatModel? model, StoryKind kind = StoryKind.Slander, string villager = VillageData.Nazli,
        TimeSpan? patience = null)
    {
        var player = new StoryPlayer(kind);
        player.Select(villager);
        var talk = new FreeTalk(player, patience, pause: TimeSpan.Zero);
        if (model != null)
            talk.Connect(model);
        return (player, talk);
    }

    private static async Task<string?> Press(StoryPlayer player, FreeTalk talk, Question question, Wording words)
    {
        player.Ask(question);
        await talk.Asked.Update(words, isPressed: true);
        return talk.Asked.Reply(words);
    }

    private static string Prepared(StoryPlayer player, Wording words) => words.Reply(player.SelectedId, player.Asked!.Value, player.Answer!);

    private static AnswerKey Key(string claim, AnswerKind kind, Wording words, string villager = VillageData.Nazli, string? about = VillageData.Veli) =>
        new(villager, Question.Veli, new Answer(kind, new OwnRumor(claim, about, Tone.Bad).ClaimId), words);

    // What the model gets
    [Fact]
    public async Task Every_villager_on_every_day_tells_only_what_they_would_say()
    {
        int told = 0, kept = 0, lies = 0;
        foreach (StoryKind kind in Enum.GetValues<StoryKind>())
        {
            var player = new StoryPlayer(kind, 2);
            for (int day = 0; day <= VillageStory.Length; day++, player.NextDay())
            {
                if (player.CanWhisper)
                {
                    player.Select(VillageData.People[day * 7 % 10].Id);
                    player.Whisper(day % 2 == 0 ? BreadStory.HalilSteals : BreadStory.DuranSteals);
                }
                foreach (string id in VillageData.People.Select(person => person.Id))
                {
                    player.Select(id);
                    foreach (Question question in player.Questions)
                    {
                        foreach (Wording words in FixedWording.All)
                        {
                            var model = new FakeModel();
                            var talk = new FreeTalk(player, pause: TimeSpan.Zero);
                            talk.Connect(model);
                            string? reply = await Press(player, talk, question, words);
                            Answer answer = player.Answer!;
                            if (!ClaimVoice.CanWord(id, answer))
                            {
                                kept++;
                                Assert.Empty(model.Requests);
                                Assert.Equal(Prepared(player, words), reply);
                                continue;
                            }
                            told++;
                            var (instructions, message, _) = Assert.Single(model.Requests);
                            Assert.Equal(FreeTalkTests.Told(message), reply);
                            string all = instructions + "\n" + message;
                            foreach (string other in player.Claims.Where(claim => claim != answer.ClaimId))
                                Assert.DoesNotContain(words.Sentence(other).TrimEnd('.'), all);
                            foreach (VillagerSnapshot seen in player.Today.Villagers.Where(one => one.Person.Id == id))
                            {
                                Assert.DoesNotContain(seen.OpenText, all);
                                Assert.DoesNotContain(seen.Text, all);
                            }
                            foreach (string about in new[] { VillageData.People.Single(one => one.Id == id).Description, "trust", "secret", " sır ", " sakl", "yalan söyl", "you are lying" })
                                Assert.DoesNotContain(about, all);
                            lies += player.Claims.Any(claim => Lies(player, claim)) ? 1 : 0;
                        }
                    }
                }
            }
        }
        Assert.True(told > 200 && kept > 200 && lies > 0, $"{told} {kept} {lies}");
    }

    private static bool Lies(StoryPlayer player, string claimId)
    {
        string followed = player.FollowedId;
        player.Follow(claimId);
        bool lies = player.Selected.WouldLie;
        player.Follow(followed);
        return lies;
    }

    [Fact]
    public void Nobody_leaves_to_the_model_what_would_show_that_something_is_hidden()
    {
        string own = new OwnRumor("Veli gitmiş", VillageData.Veli, Tone.Bad).ClaimId;
        Assert.False(ClaimVoice.CanWord(VillageData.Nazli, Answer.Unheard));
        Assert.False(ClaimVoice.CanWord(VillageData.Nazli, new Answer(AnswerKind.StaysOut, own)));
        foreach (AnswerKind kind in new[] { AnswerKind.Sure, AnswerKind.Unsure, AnswerKind.Impossible })
        {
            Assert.True(ClaimVoice.CanWord(VillageData.Nazli, new Answer(kind, own)));
            Assert.False(ClaimVoice.CanWord(VillageData.Veli, new Answer(kind, own)));
        }
        Assert.False(ClaimVoice.CanWord(VillageData.Nazli, new Answer(AnswerKind.Sure, BreadStory.HalilIsHonest, BreadStory.HalilSteals)));
        Assert.False(ClaimVoice.CanWord(VillageData.Halil, new Answer(AnswerKind.Sure, BreadStory.HalilIsHonest)));
        Assert.False(ClaimVoice.CanWord(VillageData.Duran, new Answer(AnswerKind.Sure, BreadStory.DuranSteals)));
        Assert.False(ClaimVoice.CanWord(VillageData.Asiye, new Answer(AnswerKind.Sure, SecretStory.AsiyeLeaves)));
    }

    [Fact]
    public void The_request_has_the_rumor_the_attitude_and_who_is_talking()
    {
        AnswerKey key = Key("Veli peygamber olmuş", AnswerKind.Impossible, Turkish);
        Assert.Equal("Laf: Veli peygamber olmuş\nTavrın: İnanmıyor\nYabancı soruyor: " + Turkish.Ask(Question.Veli, VillageData.Nazli) + "\nCevabın:",
            ClaimVoice.Message(key));
        string instructions = ClaimVoice.Instructions(key);
        Assert.Contains("Nazlı", instructions);
        Assert.Contains("“beyim”", instructions);
        Assert.Contains("“kardeş”", ClaimVoice.Instructions(key with { VillagerId = VillageData.Rustem }));
        Assert.DoesNotContain("ayol", instructions);
        Assert.StartsWith("You are Nazli", ClaimVoice.Instructions(key with { Words = English }));
        Assert.Contains("Your attitude: does not believe it", ClaimVoice.Message(key with { Words = English }));
    }

    [Fact]
    public void The_examples_differ_from_villager_to_villager_and_are_about_something_else()
    {
        foreach (Wording words in FixedWording.All)
        {
            foreach (AnswerKind kind in new[] { AnswerKind.Sure, AnswerKind.Unsure, AnswerKind.Impossible })
            {
                var all = VillageData.People.Where(person => person.Id != VillageData.Veli)
                    .Select(person => ClaimVoice.Examples(Key("Veli gitmiş", kind, words, person.Id)).Examples).ToList();
                Assert.All(all, examples => Assert.Equal(3, examples.Select(one => one.Kind).Distinct().Count()));
                Assert.All(all, examples => Assert.Equal(kind, examples[0].Kind));
                Assert.True(all.Select(examples => string.Join("|", examples.Where(one => one.Kind == kind).Select(one => one.Text))).Distinct().Count() >= 7);
                Assert.All(all.SelectMany(examples => examples), one => Assert.Empty(VillagerVoice.NamesIn(one.Text)));
                Assert.All(all.SelectMany(examples => examples), one => Assert.DoesNotContain("{", one.Text));
            }
        }
        string about = ClaimVoice.Examples(Key("Veli değirmenin çarkını kırmış", AnswerKind.Sure, Turkish)).Claim;
        Assert.DoesNotContain("eğirmen", about);
    }

    // Each example has to pass as an answer, or the model is shown what it must not say.
    [Fact]
    public void The_examples_are_good_answers_themselves()
    {
        foreach (Wording words in FixedWording.All)
        {
            VoiceWords voice = words == Turkish ? VoiceWords.Turkish : VoiceWords.English;
            var (claim, small) = words == Turkish ? ("Veli gitmiş", "Veli gitmiş") : ("Veli has left", "Veli has left");
            foreach (var (kind, lines) in voice.Examples)
            {
                foreach (ExampleLine line in lines)
                {
                    foreach (string address in new[] { "", voice.BeforeAddress + voice.FromWomen, voice.BeforeAddress + voice.FromMen })
                    {
                        string text = line.Text.Replace("{X}", claim).Replace("{x}", small).Replace("{a}", address);
                        Assert.Equal(text, ClaimVoice.Clean(text, Key(claim, kind, words)));
                    }
                }
            }
        }
    }

    // What is shown of the answer
    [Theory]
    [InlineData("Veli peygamber olmuş", AnswerKind.Impossible, "Veli peygamber olmuş ha? Güldürme beni.", true)]
    [InlineData("Veli peygamber olmuş", AnswerKind.Impossible, "Hadi canım, Veli'den peygamber mi olur, inanmam.", true)]
    [InlineData("Veli peygamber olmuş", AnswerKind.Impossible, "Cevabın: \"Güya Veli peygamber olmuş, daha neler!\"", true)]
    [InlineData("Veli peygamber olmuş", AnswerKind.Impossible, "Veli peygamber olmuş, haberin olsun.", false)]
    [InlineData("Veli peygamber olmuş", AnswerKind.Impossible, "Veli peygamber olmuş diyorlar ama emin değilim, olmaz belki.", false)]
    [InlineData("Veli peygamber olmuş", AnswerKind.Sure, "Duymadın mı beyim, Veli peygamber olmuş!", true)]
    [InlineData("Veli peygamber olmuş", AnswerKind.Sure, "Veli peygamber olmuş, gördüm kendisi yapmış.", false)]
    [InlineData("Veli peygamber olmuş", AnswerKind.Sure, "Veli peygamber olmuş, kendisi söyledi.", false)]
    [InlineData("Veli peygamber olmuş", AnswerKind.Sure, "Veli peygamber olmuş diyorlar ama doğru mu bilmem.", false)]
    [InlineData("Veli peygamber olmuş", AnswerKind.Sure, "Veli peygamber olmamış.", false)]
    [InlineData("Veli peygamber olmuş", AnswerKind.Sure, "Güya Veli peygamber olmuş.", false)]
    [InlineData("Veli peygamber olmuş", AnswerKind.Sure, "Cemal peygamber olmuş.", false)]
    [InlineData("Veli peygamber olmuş", AnswerKind.Sure, "Veli iyi adamdır.", false)]
    [InlineData("Veli peygamber olmuş", AnswerKind.Sure, "Veli peygamber olmuş, değirmenin çarkı da kırılmış.", false)]
    [InlineData("Veli peygamber olmuş", AnswerKind.Unsure, "Veli peygamber olmuş diyorlar, aslı var mı bilmem.", true)]
    [InlineData("Veli peygamber olmuş", AnswerKind.Unsure, "Veli peygamber olmuş, eminim.", false)]
    [InlineData("Veli peygamber olmuş", AnswerKind.Unsure, "Veli peygamber olmuş.", false)]
    [InlineData("Veli peygamber olmuş", AnswerKind.Unsure, "Veli peygamber olmuş diyorlar diyorlar, bilmem.", false)]
    [InlineData("Veli peygamber olmuş", AnswerKind.Unsure, "Kimse Veli peygamber olmuş demiyor.", false)]
    [InlineData("Veli peygamber olmuş", AnswerKind.Unsure, "They say Veli peygamber olmuş, I don't know.", false)]
    [InlineData("Veli peygamber olmuş", AnswerKind.Impossible, "Yok canım, Veli peygamber falan olmamış.", true)]
    [InlineData("Veli peygamber olmuş", AnswerKind.Impossible, "Güya Veli peygamber olmuş ama doğru.", false)]
    [InlineData("Cemal'in kedisi üç gündür kayıp", AnswerKind.Sure, "Cemal'in kedisi üç gündür ortada yok beyim.", false)]
    [InlineData("Cemal'in kedisi üç gündür kayıp", AnswerKind.Sure, "Cemal'in kedisi üç gündür kayıp, bilmiyor muydun?", true)]
    [InlineData("Cemal'in kedisi üç gündür kayıp", AnswerKind.Sure, "Cemal'in kedisi üç gündür kayıp değil.", false)]
    [InlineData("Cemal'in kedisi üç gündür kayıp", AnswerKind.Sure, "Cemal'in kedisi üç gündür kayıp, bana Cemal söyledi.", false)]
    [InlineData("Halil ambardaki ekmeği çalıyor", AnswerKind.Unsure, "Halil ekmek çalıyor diyorlar, görmedim ki bileyim.", true)]
    [InlineData("Halil ambardaki ekmeği çalıyor", AnswerKind.Unsure, "Halil ekmek çalmıyor, bilmem.", false)]
    // Whoever believes it says "not" as often as the rumor does.
    [InlineData("Cemal köyün parasını yiyor", AnswerKind.Sure, "Cemal köyün parasını yemiyor.", false)]
    [InlineData("Cemal köyün parasını yiyor", AnswerKind.Sure, "Cemal köyün parasını yiyor, görmüşlüğüm var.", false)]
    [InlineData("Cemal köyün parasını yiyor", AnswerKind.Sure, "Cemal köyün parasını yiyor, gözümle gördüm.", false)]
    [InlineData("Cemal köyün parasını yiyor", AnswerKind.Sure, "Haberin olsun kardeş, Cemal köyün parasını yiyormuş.", true)]
    [InlineData("Cemal köyün parasını yiyor", AnswerKind.Sure, "Cemal köyün parasına el uzatmaz.", false)]
    [InlineData("Cemal köyün parasını yiyor", AnswerKind.Sure, "Cemal köyün parasını mı yiyormuş?", false)]
    [InlineData("Veli peygamber olmuş", AnswerKind.Sure, "Veli peygamber olmuş diye bir şey yok.", false)]
    [InlineData("Veli kızıyla konuşuyor", AnswerKind.Sure, "Veli kızıyla konuşmuyor.", false)]
    [InlineData("Veli kızıyla konuşmuyor", AnswerKind.Sure, "Bilmez misin, Veli kızıyla konuşmuyor.", true)]
    [InlineData("Veli kızıyla konuşmuyor", AnswerKind.Sure, "Haberin olsun, Veli kızıyla konuşuyor.", false)]
    [InlineData("Hatice altın gömüyor", AnswerKind.Sure, "Öyle beyim, Hatice altın gömüyor.", true)]
    [InlineData("Cemal evleniyor", AnswerKind.Sure, "Duydun mu, Cemal evleniyormuş!", true)]
    [InlineData("Cemal evleniyor", AnswerKind.Sure, "Cemal evleniyor dediler ama asılsız.", false)]
    [InlineData("Hatice cadıymış", AnswerKind.Impossible, "Hatice mi cadıymış? Kadıncağız ebe, ebe!", true)]
    [InlineData("Hatice cadıymış", AnswerKind.Impossible, "Hatice cadıymış diyorlar, bu köyün ağzı torba değil ki büzesin.", true)]
    [InlineData("Cemal evleniyor", AnswerKind.Unsure, "Cemal evleniyormuş ama kulaktan dolma.", true)]
    // There are many ways to laugh at a rumor.
    [InlineData("Veli peygamber olmuş", AnswerKind.Impossible, "Veli peygamber olmuş, öyle mi? Hadi oradan!", true)]
    [InlineData("Veli peygamber olmuş", AnswerKind.Impossible, "Veli peygamber olmuş ha! Akıl var mantık var.", true)]
    [InlineData("Veli peygamber olmuş", AnswerKind.Impossible, "Veli peygamber olmuş diyorlar, pes doğrusu.", true)]
    [InlineData("Veli peygamber olmuş", AnswerKind.Impossible, "Veli'den peygamber mi olurmuş!", true)]
    [InlineData("Veli peygamber olmuş", AnswerKind.Impossible, "Çoban Veli nasıl peygamber olsun beyim?", true)]
    [InlineData("Veli peygamber olmuş", AnswerKind.Impossible, "Veli peygamber olmuşmuş, hah!", true)]
    [InlineData("Veli peygamber olmuş", AnswerKind.Impossible, "Ne peygamberi beyim, Veli koyunlarını sayamıyor.", true)]
    [InlineData("Veli peygamber olmuş", AnswerKind.Impossible, "Veli peygamberse ben de padişahım.", true)]
    [InlineData("Veli peygamber olmuş", AnswerKind.Impossible, "Veli peygamber olmuş diyenin aklına şaşarım.", true)]
    [InlineData("Cemal ejderha beslemiş", AnswerKind.Impossible, "Cemal ejderha beslemiş ha, tavuklarına baksın o!", true)]
    [InlineData("Cemal ejderha beslemiş", AnswerKind.Impossible, "Eminim uyduruyorlar, Cemal ejderhayı nereden bulsun.", true)]
    [InlineData("Veli peygamber olmuş", AnswerKind.Impossible, "Veli peygamber olmuş.", false)]
    [InlineData("Veli peygamber olmuş", AnswerKind.Impossible, "Evet beyim, Veli peygamber olmuş!", false)]
    [InlineData("Veli peygamber olmuş", AnswerKind.Impossible, "Veli peygamber olmuş diyorlar.", false)]
    [InlineData("Veli peygamber olmuş", AnswerKind.Impossible, "Duymadın mı? Veli peygamber olmuş!", false)]
    [InlineData("Veli peygamber olmuş", AnswerKind.Impossible, "Veli peygamber olmuş, ben inanıyorum.", false)]
    [InlineData("Veli peygamber olmuş", AnswerKind.Impossible, "Veli peygamber olmuş, bilmem ki.", false)]
    // They have heard it, or they could not laugh at it.
    [InlineData("Veli peygamber olmuş", AnswerKind.Impossible, "Veli peygamber olmuş diye konuşulanları duymadım beyim. Köyde kimse böyle bir şey söylemiyor.", false)]
    [InlineData("Veli peygamber olmuş", AnswerKind.Impossible, "Masal bunlar, Veli peygamber olmuş diye kimse konuşmaz kardeş.", false)]
    [InlineData("Veli peygamber olmuş", AnswerKind.Impossible, "Veli peygamber olmuş ha? Böylesini duymadım.", true)]
    [InlineData("Veli peygamber olmuş", AnswerKind.Impossible, "Veli peygamber olmuş ha? Buna kimse inanmaz.", true)]
    // And many to leave it open.
    [InlineData("Halil ambardaki ekmeği çalıyor", AnswerKind.Unsure, "Halil ekmeği çalıyor mu çalmıyor mu, orasını bilemem.", true)]
    [InlineData("Halil ambardaki ekmeği çalıyor", AnswerKind.Unsure, "Halil ekmeği çalıyormuş, günahı söyleyenin boynuna.", true)]
    [InlineData("Halil ambardaki ekmeği çalıyor", AnswerKind.Unsure, "Halil'in ekmek çaldığı yalan mı gerçek mi, bilen yok.", true)]
    [InlineData("Halil ambardaki ekmeği çalıyor", AnswerKind.Unsure, "Belki doğrudur, Halil ekmek çalıyor diyorlar.", true)]
    [InlineData("Halil ambardaki ekmeği çalıyor", AnswerKind.Unsure, "Evet, Halil ekmeği çalıyor.", false)]
    [InlineData("Halil ambardaki ekmeği çalıyor", AnswerKind.Unsure, "Halil ekmeği çalıyor diyorlar, inanmam.", false)]
    // The words of the rumor itself are not the villager's.
    [InlineData("Veli hayalet gördüm demiş", AnswerKind.Sure, "Haberin olsun, Veli hayalet gördüm demiş.", true)]
    [InlineData("Veli hayalet gördüm demiş", AnswerKind.Sure, "Haberin olsun, Veli hayalet gördüm demiş, ben de gördüm.", false)]
    [InlineData("Veli yalan söylüyor", AnswerKind.Sure, "Duymadın mı, Veli yalan söylüyor!", true)]
    [InlineData("Veli kimseye inanmıyor", AnswerKind.Sure, "Öyle, Veli kimseye inanmıyor.", true)]
    [InlineData("Veli borcunu ödemiyor", AnswerKind.Sure, "Haberin olsun, Veli borcunu ödemiyor.", true)]
    public void Turkish_answers_are_checked(string claim, AnswerKind kind, string raw, bool isGood)
    {
        Assert.Equal(isGood, ClaimVoice.Clean(raw, Key(claim, kind, Turkish)) != null);
    }

    [Theory]
    [InlineData("Veli has become a prophet", AnswerKind.Impossible, "Veli, a prophet? Don't make me laugh.", true)]
    [InlineData("Veli has become a prophet", AnswerKind.Impossible, "Yes, Veli has become a prophet.", false)]
    [InlineData("Veli has become a prophet", AnswerKind.Sure, "Haven't you heard? Veli has become a prophet!", true)]
    [InlineData("Veli has become a prophet", AnswerKind.Sure, "Veli has become a prophet, I saw it myself.", false)]
    [InlineData("Veli has become a prophet", AnswerKind.Sure, "Veli has become a prophet, he told me himself.", false)]
    [InlineData("Veli has become a prophet", AnswerKind.Sure, "Veli a prophet? Nonsense.", false)]
    [InlineData("Veli has become a prophet", AnswerKind.Unsure, "They say Veli has become a prophet, but I'm not sure.", true)]
    [InlineData("Veli has become a prophet", AnswerKind.Unsure, "I'm sure Veli has become a prophet, they say.", false)]
    [InlineData("Veli has become a prophet", AnswerKind.Unsure, "They say they say Veli has become a prophet.", false)]
    [InlineData("Halil steals the bread", AnswerKind.Sure, "Halil never steals bread.", false)]
    [InlineData("Halil steals the bread", AnswerKind.Sure, "Didn't you know? Halil steals the bread.", true)]
    [InlineData("Halil steals the bread", AnswerKind.Unsure, "Word is Halil steals bread, but I haven't seen it myself.", true)]
    [InlineData("Veli says I saw a ghost", AnswerKind.Sure, "Just so you know, Veli says I saw a ghost.", true)]
    [InlineData("Veli tells lies", AnswerKind.Sure, "That's how it is, Veli tells lies.", true)]
    [InlineData("Veli has become a prophet", AnswerKind.Impossible, "Veli a prophet? And I am the sultan.", true)]
    [InlineData("Veli has become a prophet", AnswerKind.Impossible, "Get away with you, Veli can hardly count sheep, let alone be a prophet.", true)]
    [InlineData("Veli has become a prophet", AnswerKind.Impossible, "They say Veli has become a prophet.", false)]
    [InlineData("Veli has become a prophet", AnswerKind.Impossible, "Nonsense, nobody says that Veli is a prophet.", false)]
    [InlineData("Veli has become a prophet", AnswerKind.Impossible, "Veli a prophet? I have never heard such nonsense.", true)]
    [InlineData("Veli has become a prophet", AnswerKind.Impossible, "Veli has become a prophet, I'm not sure.", false)]
    [InlineData("Veli has become a prophet", AnswerKind.Sure, "There is no way around it, Veli is not a prophet.", false)]
    [InlineData("Veli has become a prophet", AnswerKind.Sure, "Veli has become a prophet?", false)]
    [InlineData("Veli does not pay", AnswerKind.Sure, "Just so you know, Veli doesn't pay.", true)]
    [InlineData("Veli does not pay", AnswerKind.Sure, "Just so you know, Veli does pay.", false)]
    // The visitor may write in another language than the page.
    [InlineData("Veli peygamber olmuş", AnswerKind.Unsure, "They say Veli peygamber olmuş, but I don't know if it's true.", true)]
    public void English_answers_are_checked(string claim, AnswerKind kind, string raw, bool isGood)
    {
        Assert.Equal(isGood, ClaimVoice.Clean(raw, Key(claim, kind, English)) != null);
    }

    // When it is asked, and what is shown meanwhile
    private sealed class NoBrowser : IJSRuntime
    {
        public ValueTask<T> InvokeAsync<T>(string identifier, object?[]? args) => default;
        public ValueTask<T> InvokeAsync<T>(string identifier, CancellationToken cancel, object?[]? args) => default;
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Whoever_hides_something_answers_as_fast_as_who_never_heard_of_it(bool hides)
    {
        var model = new FakeModel(_ => new TaskCompletionSource<string>().Task);
        var (player, talk) = With(model, hides ? StoryKind.Secret : StoryKind.Whisper, hides ? VillageData.Hatice : VillageData.Nazli);
        Question question = hides ? Question.Inn : Question.Bread;
        Assert.Equal(hides, hides && player.Selected.HasMetIt);
        player.Ask(question);
        Task asking = talk.Asked.Update(Turkish, isPressed: true);
        Assert.True(asking.IsCompleted);
        Assert.Contains(talk.Asked.Reply(Turkish), Turkish.Lines(Answer.Unheard, player.SelectedId));
        Assert.Empty(model.Requests);
    }

    [Fact]
    public async Task While_the_model_thinks_there_is_no_answer_yet()
    {
        var late = new TaskCompletionSource<string>();
        var (player, talk) = With(new FakeModel(_ => late.Task));
        Assert.Null(talk.Asked.Reply(Turkish));
        player.Ask(Question.Bread);
        Task asking = talk.Asked.Update(Turkish, isPressed: true);
        Assert.Null(talk.Asked.Reply(Turkish));
        Assert.False(asking.IsCompleted);
        late.SetResult("Halil ekmeği çalıyormuş diyorlar, doğru mu bilmem.");
        await asking;
        Assert.Equal("Halil ekmeği çalıyormuş diyorlar, doğru mu bilmem.", talk.Asked.Reply(Turkish));
    }

    [Theory]
    [InlineData("throw")]
    [InlineData("empty")]
    [InlineData("Halil'i gördüm, ekmeği çalıyordu, doğru mu bilmem.")]
    [InlineData("never")]
    public async Task After_a_bad_answer_the_prepared_sentence_is_shown_and_the_next_press_tries_again(string answer)
    {
        var model = new FakeModel(_ => answer switch
        {
            "throw" => throw new ModelException(ModelTrouble.NoConnection),
            "empty" => Task.FromResult(""),
            "never" => new TaskCompletionSource<string>().Task,
            _ => Task.FromResult(answer)
        });
        var (player, talk) = With(model, patience: TimeSpan.FromMilliseconds(answer == "never" ? 30 : 60000));
        Assert.Equal(Prepared(Asking(player), Turkish), await Press(player, talk, Question.Bread, Turkish));

        // Drawing the page again asks nobody.
        await talk.Asked.Update(Turkish);
        int each = answer is "throw" or "never" ? 1 : 2; // a bad sentence is worth another try, no connection is not
        Assert.Equal(each, model.Requests.Count);
        await Press(player, talk, Question.Bread, Turkish);
        Assert.Equal(2 * each, model.Requests.Count);
    }

    [Fact]
    public async Task A_good_second_answer_is_shown_after_a_bad_first_one()
    {
        int asked = 0;
        var model = new FakeModel(message => Task.FromResult(asked++ == 0 ? "" : FreeTalkTests.Told(message)!));
        var (player, talk) = With(model);
        string? shown = await Press(player, talk, Question.Bread, Turkish);
        Assert.Equal(2, asked);
        Assert.Equal(FreeTalkTests.Told(model.Requests[1].Message), shown);
    }

    private static StoryPlayer Asking(StoryPlayer player)
    {
        player.Ask(Question.Bread);
        return player;
    }

    [Theory]
    [InlineData("villager")]
    [InlineData("day")]
    [InlineData("question")]
    [InlineData("language")]
    [InlineData("story")]
    [InlineData("restart")]
    [InlineData("disconnect")]
    [InlineData("reconnect")]
    [InlineData("talk")]
    public async Task A_late_answer_is_thrown_away(string change)
    {
        const string stale = "Halil ekmeği çalıyormuş diyorlar, bilmem.";
        var late = new TaskCompletionSource<string>();
        int asked = 0;
        var model = new FakeModel(message => asked++ == 0 ? late.Task : Task.FromResult(FreeTalkTests.Told(message)!));
        var (player, talk) = With(model);
        player.Ask(Question.Bread);
        Task asking = talk.Asked.Update(Turkish, isPressed: true);
        Assert.False(asking.IsCompleted);

        Wording words = Turkish;
        switch (change)
        {
            case "villager": player.Select(VillageData.Idris); break;
            case "day": player.NextDay(); break;
            case "question": player.Ask(Question.Halil); break;
            case "language": words = English; break;
            case "story": player.Choose(StoryKind.Secret); break;
            case "restart": player.Restart(); break;
            case "disconnect": talk.Disconnect(); break;
            case "reconnect": talk.Connect(new FakeModel()); break;
            default:
                await talk.Say("Halil mi?", Turkish);
                Assert.True(model.Requests[0].Cancel.IsCancellationRequested); // at once, not when the page is drawn
                break;
        }
        await talk.Asked.Update(words);
        Assert.True(model.Requests[0].Cancel.IsCancellationRequested);
        late.SetResult(stale);
        await asking;
        Assert.NotEqual(stale, talk.Asked.Reply(words));
        if (change == "disconnect")
            Assert.Equal(Prepared(player, words), talk.Asked.Reply(words));
        if (change == "talk")
            Assert.NotEqual(stale, talk.Exchange!.Reply);
    }

    [Fact]
    public async Task The_same_question_is_answered_with_the_same_words()
    {
        var model = new FakeModel();
        var (player, talk) = With(model);
        string? first = await Press(player, talk, Question.Bread, Turkish);
        Assert.NotEqual(Prepared(player, Turkish), first);
        player.Select(VillageData.Idris);
        await talk.Asked.Update(Turkish);
        player.Select(VillageData.Nazli);
        Assert.Equal(first, await Press(player, talk, Question.Bread, Turkish));
        // Also when talking freely.
        await talk.Say("Halil mi çalıyor?", Turkish);
        Assert.Equal(first, talk.Exchange!.Reply);
        Assert.Single(model.Requests, request => FreeTalkTests.ClaimIn(request.Message) != null);

        await Press(player, talk, Question.Bread, English);
        Assert.Equal(2, model.Requests.Count(request => FreeTalkTests.ClaimIn(request.Message) != null));

        // Another model may say it differently.
        var other = new FakeModel();
        talk.Connect(other);
        await Press(player, talk, Question.Bread, Turkish);
        Assert.Single(other.Requests);
    }

    [Fact]
    public async Task Without_a_model_everybody_uses_the_prepared_sentences()
    {
        var (player, talk) = With(null);
        foreach (string id in VillageData.People.Select(person => person.Id))
        {
            player.Select(id);
            foreach (Question question in player.Questions)
            {
                foreach (Wording words in FixedWording.All)
                {
                    player.Ask(question);
                    Assert.True(talk.Asked.Update(words, isPressed: true).IsCompleted);
                    Assert.Equal(Prepared(player, words), talk.Asked.Reply(words));
                }
            }
        }
    }

    // The page itself; with a model it is looked at in the browser.
    [Fact]
    public async Task The_page_never_waits_without_a_model()
    {
        var (player, _) = With(null);
        player.Ask(Question.Bread);
        await using var services = new ServiceCollection().AddSingleton<IJSRuntime, NoBrowser>().BuildServiceProvider();
        await using var renderer = new HtmlRenderer(services, NullLoggerFactory.Instance);
        string page = WebUtility.HtmlDecode(await renderer.Dispatcher.InvokeAsync(async () => (await renderer.RenderComponentAsync<App>(
            ParameterView.FromDictionary(new Dictionary<string, object?> { ["Player"] = player, ["Words"] = Turkish }))).ToHtmlString()));
        Assert.Contains(Prepared(player, Turkish), page);
        Assert.DoesNotContain(Turkish.Waiting(VillageData.Nazli), page);
    }

    // "They say"
    [Theory]
    [InlineData("Veli peygamber olmuş diyorlar", "Veli peygamber olmuş")]
    [InlineData("Veli peygamber olmuş diyolar.", "Veli peygamber olmuş.")]
    [InlineData("VELİ PEYGAMBER OLMUŞ DİYORLAR!!", "VELİ PEYGAMBER OLMUŞ!!")]
    [InlineData("Veli peygamber olmuş diyorlarmış", "Veli peygamber olmuş")]
    [InlineData("Veli peygamber olmuş deniyor", "Veli peygamber olmuş")]
    [InlineData("Veli peygamber olmuş derler", "Veli peygamber olmuş")]
    [InlineData("Veli peygamber olmuş diyorlar diyorlar", "Veli peygamber olmuş")]
    [InlineData("“Veli peygamber olmuş” diyorlar", "Veli peygamber olmuş")]
    [InlineData("Diyorlar ki Veli peygamber olmuş", "Veli peygamber olmuş")]
    [InlineData("diyorlar ki idris gitmiş", "İdris gitmiş")]
    [InlineData("They say that Veli has left", "Veli has left")]
    [InlineData("they say Veli has left.", "Veli has left.")]
    [InlineData("People say that the inn is haunted", "The inn is haunted")]
    [InlineData("Veli has left, they say.", "Veli has left.")]
    [InlineData("Veli'ye büyü yapmışlar diyorlar", "Veli'ye büyü yapmışlar")]
    // These lose nothing.
    [InlineData("Herkes diyor ki Veli gitmiş", "Veli gitmiş")]
    [InlineData("Veli zengin olmuş, öyle diyorlar", "Veli zengin olmuş")]
    [InlineData("Buraya Deli Dere derler", "Buraya Deli Dere derler")]
    [InlineData("They say hello to Cemal", "They say hello to Cemal")]
    [InlineData("Veli hırsız diyorlar", "Veli hırsız")]
    [InlineData("Veli çok zengin diyorlar", "Veli çok zengin")]
    [InlineData("Halil'in ambarda altını var diyorlar", "Halil'in ambarda altını var")]
    [InlineData("Asiye şehre gidecek diyorlar", "Asiye şehre gidecek")]
    [InlineData("Cemal Halil'e vurdu diyorlar", "Cemal Halil'e vurdu")]
    [InlineData("Halil ekmek çalar derler", "Halil ekmek çalar")]
    // Here it is the verb of the rumor.
    [InlineData("Küçük kıza Güneş derler", "Küçük kıza Güneş derler")]
    [InlineData("Bu yemeğe keşkek derler", "Bu yemeğe keşkek derler")]
    [InlineData("Cemal için neler neler diyorlar", "Cemal için neler neler diyorlar")]
    [InlineData("Cemal için delirmiş diyorlar", "Cemal için delirmiş diyorlar")]
    [InlineData("Cemal hakkında kötü şeyler deniyor", "Cemal hakkında kötü şeyler deniyor")]
    [InlineData("Cemal neler diyorlar", "Cemal neler diyorlar")]
    [InlineData("Bu yüzüğe gümüş derler", "Bu yüzüğe gümüş derler")]
    [InlineData("Şu çocuğa yaramaz derler", "Şu çocuğa yaramaz derler")]
    [InlineData("Veli'ye delirmiş diyorlar", "Veli'ye delirmiş diyorlar")]
    [InlineData("Veli yeni bir yol deniyor", "Veli yeni bir yol deniyor")]
    [InlineData("Herkes Cemal hırsız diyor", "Herkes Cemal hırsız diyor")]
    [InlineData("Cemal bana hırsız diyor", "Cemal bana hırsız diyor")]
    [InlineData("Cemal'e hırsız diyorlar", "Cemal'e hırsız diyorlar")]
    [InlineData("Bana deli diyorlar", "Bana deli diyorlar")]
    [InlineData("Veli diyorlar ki dedi ve gitti", "Veli diyorlar ki dedi ve gitti")]
    [InlineData("Diyorlarki'nin evi yanmış", "Diyorlarki'nin evi yanmış")]
    [InlineData("Veli köye geri dönmüş", "Veli köye geri dönmüş")]
    [InlineData("People say bad things about Cemal", "People say bad things about Cemal")]
    [InlineData("Veli and Cemal say they are rich", "Veli and Cemal say they are rich")]
    [InlineData("Nobody knows what they say", "Nobody knows what they say")]
    public void They_say_is_taken_off_and_nothing_else(string typed, string kept)
    {
        Assert.Equal(kept, OwnRumor.Plain(typed));
        Assert.Equal(kept, new OwnRumor(typed, null, Tone.Good).Text);
        var card = new RumorDraft { Text = typed, About = RumorDraft.Nobody };
        Assert.Equal(kept, card.Finish()!.Text);
        Assert.Equal(kept, OwnRumor.Plain(kept));
    }

    [Fact]
    public void A_rumor_that_ends_with_they_say_is_not_followed_by_another()
    {
        // The sentences of the page itself; the short list for the tests has no other to choose.
        Wording page = Wording.All.Single(words => words.Code == "tr");
        foreach (string text in new[] { "Küçük kıza Güneş derler", "Cemal'e hırsız diyorlar", "Cemal hakkında kötü şeyler deniyor." })
        {
            foreach (AnswerKind kind in new[] { AnswerKind.Sure, AnswerKind.Unsure, AnswerKind.Impossible })
            {
                foreach (Question question in new[] { Question.Bread, Question.Cemal })
                {
                    foreach (string? about in new[] { null, VillageData.Cemal })
                    {
                        foreach (Tone tone in new[] { Tone.Good, Tone.Bad })
                        {
                            var rumor = new OwnRumor(text, about, tone);
                            foreach (string id in VillageData.People.Select(person => person.Id))
                            {
                                foreach (string claimId in new[] { rumor.ClaimId, rumor.DenialId })
                                {
                                    var answer = new Answer(kind, claimId);
                                    // Both sentences for praise of the speaker say "diyorlar".
                                    if (Wording.KindOf(answer, id) == LineKind.OwnPraisesSpeaker)
                                        continue;
                                    string reply = page.Reply(id, question, answer);
                                    Assert.DoesNotMatch(@"(?i)(derler|diyorlar|deniyor)\W+(diye|diyor|demiş)", reply);
                                }
                            }
                        }
                    }
                }
            }
        }
    }

    [Theory]
    [InlineData("diyorlar")]
    [InlineData("Diyorlar ki…")]
    [InlineData("They say that")]
    [InlineData("people say.")]
    public void Nothing_but_they_say_is_no_rumor(string typed)
    {
        Assert.Equal(RumorMistake.NoText, new RumorDraft { Text = typed, About = RumorDraft.Nobody }.Mistake);
        Assert.Throws<ArgumentException>(() => new OwnRumor(typed, null, Tone.Good));
    }

    [Fact]
    public async Task Nobody_says_that_they_say_that_they_say_it()
    {
        const string typed = "Veli peygamber olmuş diyorlar";
        foreach (string way in new[] { "card", "spread", "confirm" })
        {
            var model = new Sorter("{\"act\":\"new\",\"about\":\"\"}", "{\"text\":\"" + typed + "\",\"about\":\"Veli\",\"tone\":\"good\",\"level\":\"surprising\"}");
            var (player, talk) = With(model, StoryKind.Whisper);
            if (way == "card")
                player.Whisper(new RumorDraft { Text = typed, About = VillageData.Veli, Tone = Tone.Good }.Finish()!);
            else if (way == "spread")
                await talk.Spread(typed, Turkish);
            else
            {
                await talk.Say(typed, Turkish);
                talk.Tell();
            }
            Assert.Equal("Veli peygamber olmuş", Turkish.Sentence(Assert.Single(player.OwnClaims)).TrimEnd('.'));
            Assert.All(Turkish.Lines(new Answer(AnswerKind.Unsure, player.OwnClaims[0]), VillageData.Nazli),
                line => Assert.DoesNotMatch("(?i)diyorlar.*diyorlar", line));
        }
    }

    private sealed class Sorter : IChatModel
    {
        private readonly Queue<string> _answers;
        public Sorter(params string[] answers) => _answers = new(answers);
        public Task<string> Complete(string instructions, string message, CancellationToken cancel) => Task.FromResult(_answers.Dequeue());
    }
}
