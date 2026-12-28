using Lafebe.Demo;
using Lafebe.Village;

namespace Lafebe.Tests;

/// <summary>Talking to the villagers of the demo without a language model.</summary>
public class ConversationTests
{
    private const int Runs = 12;

    /// <summary>One villager, asked one question on one day of one run.</summary>
    private sealed record Moment(VillageStory Story, int Day, string PersonId, Question Question, Answer Answer)
    {
        public IEnumerable<(Belief Belief, Speech Speech)> Known => Conversation.ClaimsOf(Question).Select(claimId =>
            (Story.World.GetBelief(PersonId, claimId), Story.World.WhatWouldSay(PersonId, claimId)));

        public override string ToString() => $"{Story.GetType().Name} day {Day}: {PersonId}, {Question}: {Answer}";
    }

    // In the third story the visitor whispers something else to somebody else every day, differently in every run.
    private static (string Listener, string ClaimId) WhisperOf(int run, int day) => (
        VillageData.People[(run * 3 + day * 7) % VillageData.People.Count].Id,
        new[] { BreadStory.HalilSteals, BreadStory.DuranSteals, BreadStory.HalilIsHonest }[(run + day) % 3]);

    /// <summary>Every villager and question on every day of all stories. The world of a moment moves on after it.</summary>
    private static IEnumerable<Moment> Moments() =>
        from run in Enumerable.Range(1, Runs)
        from kind in Enum.GetValues<StoryKind>()
        from moment in Moments(kind, run)
        select moment;

    private static IEnumerable<Moment> Moments(StoryKind kind, int run)
    {
        VillageStory story = kind == StoryKind.Slander ? new SlanderStory(run)
            : kind == StoryKind.Secret ? new SecretStory(run) : new WhisperStory(run);
        for (int day = 0; day <= VillageStory.Length; day++)
        {
            if (day > 0)
                story.AdvanceDay();
            if (story is WhisperStory whisper && day < VillageStory.Length)
                whisper.Whisper(WhisperOf(run, day).Listener, WhisperOf(run, day).ClaimId);
            foreach (Villager person in VillageData.People)
            {
                foreach (Question question in Conversation.QuestionsFor(story))
                    yield return new Moment(story, day, person.Id, question, Conversation.Ask(story, person.Id, question));
            }
        }
    }

    // Questions
    [Fact]
    public void Every_story_has_its_own_questions()
    {
        Assert.Equal(new[] { Question.Bread, Question.Halil }, new StoryPlayer(StoryKind.Slander).Questions);
        Assert.Equal(new[] { Question.Bread, Question.Halil }, new StoryPlayer(StoryKind.Whisper).Questions);
        Assert.Equal(new[] { Question.Inn, Question.Asiye }, new StoryPlayer(StoryKind.Secret).Questions);
        Assert.Throws<ArgumentException>(() => new StoryPlayer(StoryKind.Secret).Ask(Question.Bread));
    }

    [Fact]
    public void The_questions_do_not_name_the_thief_or_the_secret()
    {
        foreach (Villager person in VillageData.People)
        {
            // The other questions are only there after the visitor named that villager.
            foreach (Question question in new VillageStory[] { new SlanderStory(), new SecretStory(), new WhisperStory() }
                .SelectMany(Conversation.QuestionsFor).Distinct())
            {
                Assert.DoesNotContain("Duran", FixedWording.Turkish.Ask(question, person.Id) + FixedWording.English.Ask(question, person.Id));
                Assert.DoesNotContain("sat", FixedWording.Turkish.Ask(question, person.Id));
                Assert.DoesNotContain("sell", FixedWording.English.Ask(question, person.Id));
            }
        }
        Assert.Equal("Senin için ne diyorlar?", FixedWording.Turkish.Ask(Question.Halil, VillageData.Halil));
        Assert.Equal("Asiye için ne diyorlar?", FixedWording.Turkish.Ask(Question.Asiye, VillageData.Halil));
        Assert.Equal("What do people say about you?", FixedWording.English.Ask(Question.Asiye, VillageData.Asiye));
    }

    // Keeping quiet
    [Fact]
    public void Who_hides_something_answers_exactly_like_somebody_who_never_heard_it()
    {
        int unheard = 0, secrets = 0, guilt = 0;
        foreach (Moment moment in Moments())
        {
            var known = moment.Known.ToList();
            if (known.Any(one => one.Speech.Kind != SpeechKind.Silence))
                continue;

            bool heard = known.Any(one => one.Belief.Hearings.Count > 0);
            bool keepsSecret = moment.Story is SecretStory
                && (moment.PersonId is VillageData.Asiye || known[0].Belief.Hearings.Any(h => h.FromId == VillageData.Asiye));
            bool hidesGuilt = moment.PersonId == VillageData.Duran && heard;
            if (heard && !keepsSecret && !hidesGuilt)
                continue;

            unheard += keepsSecret || hidesGuilt ? 0 : 1;
            secrets += keepsSecret ? 1 : 0;
            guilt += hidesGuilt ? 1 : 0;
            Assert.True(moment.Answer == new Answer(AnswerKind.Unheard), moment.ToString());
        }
        Assert.True(unheard > 100 && secrets > 100 && guilt > 10, $"{unheard} {secrets} {guilt}");
    }

    // The words, with tags too: compared with the first evening, when nobody but Asiye and the thief knew anything.
    [Fact]
    public void In_every_story_on_every_day_the_words_do_not_show_who_hides_something()
    {
        var first = new WhisperStory();
        var known = new Dictionary<(Wording, string, Question, Answer), string>();
        IReadOnlyList<Wording> all = FixedWording.AlsoWithTags;
        int hidden = 0;
        foreach (Moment moment in Moments())
        {
            foreach (Wording words in all)
            {
                string said = words.Reply(moment.PersonId, moment.Question, moment.Answer);
                var key = (words, moment.PersonId, moment.Question, moment.Answer);
                Assert.True(known.TryAdd(key, said) || known[key] == said, moment.ToString());
                if (moment.Answer.Kind != AnswerKind.Unheard || moment.Story is SecretStory)
                    continue;
                Assert.Equal(words.Reply(moment.PersonId, moment.Question, Conversation.Ask(first, moment.PersonId, moment.Question)), said);
                hidden += moment.Known.Any(one => one.Belief.Hearings.Count > 0) ? 1 : 0;
            }
        }
        Assert.True(hidden > 10, $"{hidden}");
    }

    // And the other way round: who heard something and has nothing to hide never pretends otherwise.
    [Fact]
    public void Who_hides_nothing_never_claims_to_have_heard_nothing()
    {
        int heardAndSilent = 0;
        foreach (Moment moment in Moments())
        {
            // The thief may hide everything about the bread; everybody else has nothing to hide in the stories about it.
            var known = moment.Known.ToList();
            bool hides = moment.Story is SecretStory
                ? moment.PersonId == VillageData.Asiye || known[0].Belief.Hearings.Any(h => h.FromId == VillageData.Asiye)
                : moment.PersonId == VillageData.Duran && moment.Question == Question.Bread;
            if (hides || known.All(one => one.Belief.Hearings.Count == 0))
                continue;

            heardAndSilent += known.All(one => one.Speech.Kind == SpeechKind.Silence) ? 1 : 0;
            Assert.True(moment.Answer.Kind != AnswerKind.Unheard, moment.ToString());
        }
        Assert.True(heardAndSilent > 50, $"{heardAndSilent}");
    }

    // Believing a good word without caring about it is a stance of its own in the engine.
    [Theory]
    [InlineData(BreadStory.HalilIsHonest)]
    [InlineData(BreadStory.HalilSteals)]
    public void Veli_admits_having_heard_whatever_was_whispered(string claimId)
    {
        var player = new StoryPlayer(StoryKind.Whisper);
        player.Select(VillageData.Veli);
        player.Ask(Question.Halil);
        Assert.Equal(Answer.Unheard, player.Answer);

        player.Whisper(claimId);

        Assert.Equal(Answer.StaysOut, player.Answer);
    }

    // The same person before and after: nothing about the answer shows that there is something to hide now.
    [Fact]
    public void The_thief_says_the_same_before_and_after_hearing_of_the_theft()
    {
        foreach (Wording words in FixedWording.AlsoWithTags)
        {
            var player = new StoryPlayer(StoryKind.Whisper);
            player.Select(VillageData.Duran);
            player.Ask(Question.Bread);
            string before = words.Reply(VillageData.Duran, Question.Bread, player.Answer!);

            player.Whisper(BreadStory.DuranSteals);

            Assert.True(player.Selected.HasMetIt);
            Assert.Equal(before, words.Reply(VillageData.Duran, Question.Bread, player.Answer!));
        }
    }

    [Fact]
    public void Only_somebody_who_heard_it_and_hides_nothing_says_that_they_stay_out_of_it()
    {
        var staying = Moments().Where(moment => moment.Answer.Kind == AnswerKind.StaysOut).Select(moment =>
        {
            Assert.Null(moment.Answer.ClaimId);
            Assert.Contains(moment.Known, one => one.Belief.Hearings.Count > 0);
            Assert.All(moment.Known, one => Assert.Equal(SpeechKind.Silence, one.Speech.Kind));
            return moment.PersonId;
        }).ToHashSet();

        Assert.Equal(new[] { VillageData.Veli }, staying);
    }

    // A secret the owner told somebody who does not care about it does not happen in the village, but must not leak either.
    [Fact]
    public void A_secret_from_the_owner_is_not_admitted_even_by_somebody_who_does_not_care()
    {
        var story = new SecretStory();
        story.World.SetImportance(VillageData.Veli, story.Rumor, 0);
        story.World.Tell(VillageData.Nazli, VillageData.Veli, story.Rumor, day: 0);
        Assert.Equal(Answer.StaysOut, Conversation.Ask(story, VillageData.Veli, Question.Inn));

        story = new SecretStory();
        story.World.SetImportance(VillageData.Veli, story.Rumor, 0);
        story.World.Tell(VillageData.Asiye, VillageData.Veli, story.Rumor, day: 0);
        Assert.Equal(Stance.Indifferent, story.World.GetBelief(VillageData.Veli, story.Rumor).Stance);
        Assert.Equal(Answer.Unheard, Conversation.Ask(story, VillageData.Veli, Question.Inn));
    }

    // The sentences are only shared out among those who can need them.
    [Fact]
    public void Everybody_who_gets_into_a_situation_was_counted_on()
    {
        Assert.All(Moments(), moment => Assert.True(
            VillagerLines.CanSay(Wording.KindOf(moment.Answer, moment.PersonId), moment.PersonId, moment.Question)
            && (moment.Answer.DeniedId == null
                || VillagerLines.CanSay(Wording.DenialOf(moment.Answer.DeniedId, moment.PersonId), moment.PersonId, moment.Question)),
            moment.ToString()));
        Assert.False(VillagerLines.CanSay(LineKind.SureDuranSteals, VillageData.Duran, Question.Bread));
        Assert.False(VillagerLines.CanSay(LineKind.SureDuranSteals, VillageData.Halil, Question.Halil));
        Assert.True(VillagerLines.CanSay(LineKind.SureDuranSteals, VillageData.Halil, Question.Bread));
    }

    // Saying something
    [Fact]
    public void The_answer_says_what_the_engine_says()
    {
        int namesBeforeGoodWords = 0;
        var kinds = new HashSet<AnswerKind>();
        foreach (Moment moment in Moments())
        {
            var told = moment.Known.Where(one => one.Speech.Kind != SpeechKind.Silence).ToList();
            kinds.Add(moment.Answer.Kind);
            if (told.Count == 0)
            {
                Assert.True(moment.Answer.ClaimId == null && moment.Answer.DeniedId == null, moment.ToString());
                continue;
            }

            Assert.True(told.Any(one => (one.Speech.ClaimId, one.Speech.DeniedClaimId) == (moment.Answer.ClaimId, moment.Answer.DeniedId)),
                moment.ToString());
            if (told.Any(one => one.Speech.Kind == SpeechKind.Lie))
                continue;

            // Without lies, whoever sounds sure is sure, and nobody hides a firm belief behind a doubtful one.
            bool believes = moment.Story.World.GetBelief(moment.PersonId, moment.Answer.ClaimId!).Stance == Stance.Believes;
            Assert.True(moment.Answer.Kind == (believes ? AnswerKind.Sure : AnswerKind.Unsure), moment.ToString());
            // Who asks for the thief gets a name if there is one, even if the good word about Halil is believed more.
            if (moment.Question == Question.Bread && told.Any(one => one.Speech.ClaimId != BreadStory.HalilIsHonest))
            {
                Assert.True(moment.Answer.ClaimId != BreadStory.HalilIsHonest, moment.ToString());
                namesBeforeGoodWords += told.Any(one => one.Speech.ClaimId == BreadStory.HalilIsHonest) ? 1 : 0;
                told.RemoveAll(one => one.Speech.ClaimId == BreadStory.HalilIsHonest);
            }
            believes = believes || told.All(one => moment.Story.World.GetBelief(moment.PersonId, one.Speech.ClaimId!).Stance != Stance.Believes);
            Assert.True(believes, moment.ToString());
            int Strength(string claimId) => moment.Story.World.GetBelief(moment.PersonId, claimId).Strength;
            Assert.True(told.All(one => Strength(one.Speech.ClaimId!) <= Strength(moment.Answer.ClaimId!)), moment.ToString());
        }
        // Nothing in the stories is exaggerated.
        Assert.Equal(Enum.GetValues<AnswerKind>().Where(kind => kind != AnswerKind.Impossible).ToHashSet(), kinds);
        Assert.True(namesBeforeGoodWords > 10, $"{namesBeforeGoodWords}");
    }

    [Fact]
    public void A_lie_cannot_be_told_from_the_truth()
    {
        var lies = new HashSet<(string PersonId, Question Question, Answer Answer)>();
        var motives = new HashSet<LieMotive>();
        foreach (Moment moment in Moments())
        {
            var lie = moment.Known.Select(one => one.Speech).FirstOrDefault(speech => speech.Kind == SpeechKind.Lie);
            if (lie == null)
                continue;
            motives.Add(lie.Motive);
            lies.Add((moment.PersonId, moment.Question, moment.Answer));
        }

        // The same person who means it, here because of proof, says it word for word like that.
        Assert.Equal(3, motives.Count);
        Assert.All(lies, lie =>
        {
            string claim = lie.Answer.ClaimId!;
            Assert.Contains(claim, new[] { BreadStory.HalilSteals, BreadStory.DuranSteals });
            var story = new WhisperStory();
            // The stubborn turn away the first time.
            story.World.ShowProof(lie.PersonId, claim);
            story.World.ShowProof(lie.PersonId, claim);
            story.Whisper(lie.PersonId, claim);
            Assert.Equal(SpeechKind.Claim, story.World.WhatWouldSay(lie.PersonId, claim).Kind);
            Assert.Equal(Stance.Believes, story.World.GetBelief(lie.PersonId, claim).Stance);

            // Only a liar brings Duran up when the question is about Halil, but in the words everybody has for it.
            Answer meant = Conversation.Ask(story, lie.PersonId, claim == BreadStory.DuranSteals ? Question.Bread : lie.Question);
            Assert.All(FixedWording.AlsoWithTags, words => Assert.Equal(
                words.Reply(lie.PersonId, lie.Question, meant), words.Reply(lie.PersonId, lie.Question, lie.Answer)));
        });
    }

    // Asking changes nothing
    [Fact]
    public void Asking_changes_nothing_in_the_village()
    {
        for (int run = 1; run <= 5; run++)
        {
            foreach (var (asked, quiet) in new (VillageStory, VillageStory)[]
                { (new SlanderStory(run), new SlanderStory(run)), (new SecretStory(run), new SecretStory(run)), (new WhisperStory(run), new WhisperStory(run)) })
            {
                for (int day = 0; day <= VillageStory.Length; day++)
                {
                    if (day > 0)
                    {
                        asked.AdvanceDay();
                        quiet.AdvanceDay();
                    }
                    else
                    {
                        (asked as WhisperStory)?.Whisper(VillageData.Nazli, BreadStory.HalilSteals);
                        (quiet as WhisperStory)?.Whisper(VillageData.Nazli, BreadStory.HalilSteals);
                    }
                    foreach (Villager person in VillageData.People)
                    {
                        foreach (Question question in Conversation.QuestionsFor(asked))
                            Conversation.Ask(asked, person.Id, question);
                    }
                    // The save holds everything, the random numbers too.
                    Assert.Equal(quiet.World.Save(), asked.World.Save());
                }
            }
        }
    }

    // Old days
    [Theory]
    [InlineData(StoryKind.Slander)]
    [InlineData(StoryKind.Secret)]
    [InlineData(StoryKind.Whisper)]
    public void On_an_old_day_everybody_answers_with_what_they_knew_then(StoryKind kind)
    {
        int changed = 0;
        for (int run = 1; run <= Runs; run++)
        {
            var expected = Moments(kind, run).ToDictionary(moment => (moment.Day, moment.PersonId, moment.Question), moment => moment.Answer);
            var player = new StoryPlayer(kind, run);
            for (int day = 0; day <= VillageStory.Length; day++)
            {
                if (day > 0)
                    player.NextDay();
                if (player.CanWhisper)
                {
                    player.Select(WhisperOf(run, day).Listener);
                    player.Whisper(WhisperOf(run, day).ClaimId);
                }
            }

            for (int day = VillageStory.Length; day >= 0; day--)
            {
                player.GoTo(day);
                foreach (Villager person in VillageData.People)
                {
                    player.Select(person.Id);
                    foreach (Question question in player.Questions)
                    {
                        player.Ask(question);
                        foreach (string followed in player.Claims)
                        {
                            player.Follow(followed);
                            Assert.Equal(expected[(day, person.Id, question)], player.Answer);
                        }
                        changed += player.Answer == expected[(VillageStory.Length, person.Id, question)] ? 0 : 1;
                    }
                }
            }
        }
        Assert.True(changed > 50, $"{changed}");
    }

    [Fact]
    public void The_question_stays_while_the_visitor_goes_from_one_villager_to_the_next()
    {
        var player = new StoryPlayer(StoryKind.Slander);
        Assert.Null(player.Asked);
        Assert.Null(player.Answer);

        player.Ask(Question.Bread);
        player.Select(VillageData.Nazli);
        Assert.Equal(BreadStory.HalilSteals, player.Answer!.ClaimId);
        player.Select(VillageData.Idris);
        Assert.Equal(Answer.Unheard, player.Answer);
        player.NextDay();
        Assert.Equal(Question.Bread, player.Asked);

        player.Choose(StoryKind.Secret);
        Assert.Null(player.Asked);
    }

    // Words
    private static readonly string[] Claims =
        { BreadStory.HalilSteals, BreadStory.HalilIsHonest, BreadStory.DuranSteals, SecretStory.AsiyeLeaves };

    private static IEnumerable<Answer> Answers() => new[] { Answer.Unheard, Answer.StaysOut }
        .Concat(Claims.SelectMany(claimId => new[] { new Answer(AnswerKind.Unsure, claimId), new Answer(AnswerKind.Sure, claimId) }));

    // The languages do not need equally many sentences.
    [Fact]
    public void The_sentence_depends_on_the_villager_and_the_question_and_nothing_else()
    {
        foreach (Wording words in FixedWording.All)
        {
            // Read again, and asked in another order.
            Wording again = words == FixedWording.Turkish
                ? new TurkishWording(VillagerLines.Parse(FixedWording.TurkishLines, LineFile.Turkish))
                : new EnglishWording(VillagerLines.Parse(FixedWording.EnglishLines, LineFile.English));
            var replies = (
                from person in VillageData.People from question in Enum.GetValues<Question>() from answer in Answers()
                select (person.Id, question, answer, words.Reply(person.Id, question, answer))).ToList();
            foreach (var (id, question, answer, reply) in Enumerable.Reverse(replies))
            {
                Assert.Contains(reply, words.Lines(answer, id));
                Assert.Equal(reply, again.Reply(id, question, answer));
                // The two questions of a story get different sentences, and it does not matter which story it is.
                Assert.NotEqual(reply, words.Reply(id, question ^ (Question)1, answer));
                Assert.Equal(reply, words.Reply(id, (Question)(((int)question + 2) % 4), answer));
            }
        }
    }

    // Written here by hand: the choice may not depend on anything that is different the next time the page is opened.
    [Theory]
    [InlineData(VillageData.Idris, "Bana bir şey diyen olmadı.", "Nobody has said anything to me.")]
    [InlineData(VillageData.Duran, "Valla benim kulağıma bir şey gelmedi.", "I can't say I've heard anything.")]
    [InlineData(VillageData.Nazli, "Ekmeği çalan Halil diyorlar. Vebali söyleyenin boynuna.", "Halil is the bread thief, they say. Don't take my word for it.")]
    public void The_sentences_are_the_same_whenever_the_page_is_opened(string id, string turkish, string english)
    {
        Answer answer = new StoryPlayer(StoryKind.Slander).Today.Ask(id, Question.Bread);

        Assert.Equal((turkish, english),
            (FixedWording.Turkish.Reply(id, Question.Bread, answer), FixedWording.English.Reply(id, Question.Bread, answer)));
    }

    [Fact]
    public void Not_everybody_uses_the_same_sentence()
    {
        Assert.True(VillageData.People.Select(person => FixedWording.Turkish.Reply(person.Id, Question.Bread, Answer.Unheard)).Distinct().Count() > 2);
    }

    [Fact]
    public void Halil_speaks_of_themselves_in_the_first_person()
    {
        var answer = new Answer(AnswerKind.Sure, BreadStory.HalilIsHonest, BreadStory.HalilSteals);

        Assert.Equal("Bana hırsız diyorlar, yalan. Ben kimsenin hakkını yemem, bütün köy bilir.",
            FixedWording.Turkish.Reply(VillageData.Halil, Question.Bread, answer));
        Assert.StartsWith("Halil'e hırsız diyorlar, yalan. ", FixedWording.Turkish.Reply(VillageData.Zeynep, Question.Bread, answer));
        Assert.All(Moments().Where(moment => moment.PersonId == VillageData.Halil), moment =>
        {
            Assert.DoesNotContain("Halil", FixedWording.Turkish.Reply(VillageData.Halil, moment.Question, moment.Answer));
            Assert.DoesNotContain("Halil", FixedWording.English.Reply(VillageData.Halil, moment.Question, moment.Answer));
        });
    }
}
