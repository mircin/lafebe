using System.Text.RegularExpressions;

namespace Lafebe.Demo;

/// <summary>Something the examples can be about. No villager is named, so that no name can slip into an answer.</summary>
/// <param name="Stems">Small plain letters by which it is recognized in a claim or an answer.</param>
public sealed record ExampleTopic(string Capital, string Small, params string[] Stems);

/// <summary>An example of how somebody talks; without a tag anybody could say it.</summary>
public sealed record ExampleLine(Tag? Tag, string Text);

/// <summary>
/// What <see cref="ClaimVoice"/> needs in one language: the instructions for the model, the examples and the signs by
/// which an answer is refused. {x} and {X} stand for the topic, {a} for how the villager addresses the stranger.
/// </summary>
public sealed class VoiceWords
{
    private const RegexOptions Plain = RegexOptions.CultureInvariant;

    public required string Who { get; init; }
    public required string Tempered { get; init; }
    public required string Addresses { get; init; }
    public required string Rules { get; init; }
    public required string ExamplesTitle { get; init; }
    public required string Request { get; init; }
    public required string FromWomen { get; init; }
    public required string FromMen { get; init; }
    public required string BeforeAddress { get; init; }
    public required IReadOnlyDictionary<AnswerKind, string> Attitudes { get; init; }
    public required IReadOnlyDictionary<Tag, string> Temper { get; init; }
    public required IReadOnlyList<ExampleTopic> Topics { get; init; }
    public required IReadOnlyDictionary<AnswerKind, ExampleLine[]> Examples { get; init; }

    /// <summary>Small letters as this language writes them; the patterns below read those.</summary>
    public required Func<string, string> Small { get; init; }

    /// <summary>What a model sometimes puts in front of its answer.</summary>
    public required Regex Label { get; init; }

    /// <summary>They claim to have been there or to have it from the person themselves. Nobody in the stories told them so.</summary>
    public required Regex Witness { get; init; }

    /// <summary>"They say they say".</summary>
    public required Regex Twice { get; init; }

    public required Regex Doubts { get; init; }
    public required Regex PassesOn { get; init; }
    /// <summary>They say that it is true.</summary>
    public required Regex Affirms { get; init; }

    /// <summary>They are certain, or bring it as news; of what, the rest has to show.</summary>
    public required Regex Certain { get; init; }

    /// <summary>Words that say nothing about the attitude.</summary>
    public required Regex Fillers { get; init; }

    /// <summary>"Haven't you heard?"</summary>
    public required Regex AsksBack { get; init; }

    /// <summary>The particle that makes a question, where the language has one.</summary>
    public required Regex Questions { get; init; }

    /// <summary>A word that is asked, not said: "çalmıyor mu".</summary>
    public required Regex Asked { get; init; }

    /// <summary>Every kind of "not", and "lie".</summary>
    public required Regex No { get; init; }

    public required Regex Rejects { get; init; }

    /// <summary>The rumor turned into its opposite with "not".</summary>
    public required Regex Denies { get; init; }

    /// <summary>They cannot decide; whoever finds something impossible has decided.</summary>
    public required Regex Undecided { get; init; }

    public required Regex Unheard { get; init; }

    /// <summary>They have not heard it, or nobody says it. Wrong for somebody who laughs at what they heard.</summary>
    public required Regex NobodySaysSo { get; init; }

    public static VoiceWords Of(Wording words) => words.Code == "tr" ? Turkish : English;

    public static readonly VoiceWords Turkish = new()
    {
        Who = "Sen küçük bir köyde yaşayan {0} adlı köylüsün. Köyü gezen bir yabancıyla konuşuyorsun.",
        Tempered = "Huyun: {0}.",
        Addresses = "Yabancıya ara sıra “{0}” dersin.",
        Rules = "Günlük, doğal Türkçeyle tek kısa cümle ya da iki kısa cümle söyle. Yalnız ağzından çıkan sözü yaz. Tırnak kullanma. "
            + "Yeni bilgi ekleme, kendin görmüş gibi konuşma. Örnekleri aynen tekrarlama, kendi cümleni kur.",
        ExamplesTitle = "Örnekler (laf: {0}):",
        Request = "Laf: {0}\nTavrın: {1}\nYabancı soruyor: {2}\nCevabın:",
        FromWomen = "beyim",
        FromMen = "kardeş",
        BeforeAddress = " ",
        Attitudes = new Dictionary<AnswerKind, string>
        {
            [AnswerKind.Sure] = "İnanıyor", [AnswerKind.Unsure] = "Emin değil", [AnswerKind.Impossible] = "İnanmıyor"
        },
        Temper = VillagerTags.Turkish.Where(one => one.Key is >= Tag.HotTempered and <= Tag.Skeptical).ToDictionary(one => one.Key, one => one.Value),
        Topics = new ExampleTopic[]
        {
            new("Değirmenin çarkı kırılmış", "değirmenin çarkı kırılmış", "degirmen", "carki"),
            new("Köprü yıkılmış", "köprü yıkılmış", "kopru", "yikil")
        },
        Examples = new Dictionary<AnswerKind, ExampleLine[]>
        {
            [AnswerKind.Sure] = new ExampleLine[]
            {
                new(null, "Duymadın mı{a}, {x}!"),
                new(null, "Haberin olsun{a}, {x}."),
                new(null, "Öyle{a}, {x}."),
                new(Tag.HotTempered, "{X} işte, daha ne olsun!"),
                new(Tag.Calm, "{X}, olur böyle şeyler."),
                new(Tag.Talkative, "Ah bir bilsen neler oluyor, {x}!"),
                new(Tag.Quiet, "{X}. Öyle."),
                new(Tag.Proud, "Ben söylüyorsam öyledir, {x}."),
                new(Tag.Humble, "Benden duymuş olma ama {x}."),
                new(Tag.Stubborn, "Kim ne derse desin, {x}."),
                new(Tag.Skeptical, "Düşündüm taşındım, {x}.")
            },
            [AnswerKind.Unsure] = new ExampleLine[]
            {
                new(null, "{X} diyorlar{a} ama doğru mu bilmem."),
                new(null, "{X} diye duydum{a}, aslı var mı bilmem."),
                new(null, "Belki {x}{a}, belki de laftır."),
                new(Tag.HotTempered, "{X} diyorlar, doğrusunu ben nereden bileyim!"),
                new(Tag.Calm, "{X} diyorlar, bekleyip görelim."),
                new(Tag.Talkative, "Herkes bunu konuşuyor, {x} diyorlar. Doğru mu acaba?"),
                new(Tag.Quiet, "{X} diyorlar. Bilmem."),
                new(Tag.Proud, "{X} diyorlar, emin olmadan bir şey demem."),
                new(Tag.Humble, "{X} diyorlar, benim aklım ermez."),
                new(Tag.Stubborn, "{X} diyorlar ama daha ikna olmadım."),
                new(Tag.Skeptical, "{X} diyorlar, emin değilim, sorup öğrenmek lazım.")
            },
            [AnswerKind.Impossible] = new ExampleLine[]
            {
                new(null, "{X} ha? Güldürme beni{a}."),
                new(null, "Güya {x}{a}. Masal bunlar."),
                new(null, "Yok artık{a}, {x} öyle mi? Buna kim inanır!"),
                new(Tag.HotTempered, "{X} ha? Bırak bu saçmalıkları!"),
                new(Tag.Calm, "Güya {x}. Olacak iş değil."),
                new(Tag.Talkative, "Neler uyduruyorlar, güya {x}! Daha neler!"),
                new(Tag.Quiet, "{X} öyle mi? Olmaz."),
                new(Tag.Proud, "Beni kandıramazsın, {x} lafına inanmam."),
                new(Tag.Humble, "Güya {x}. Benim aklım almaz."),
                new(Tag.Stubborn, "Güya {x}. Kim ne derse desin, inanmam."),
                new(Tag.Skeptical, "{X} öyle mi? Görmeden inanmam.")
            }
        },
        Small = Understanding.InTurkishSmallLetters,
        Label = new(@"^[\s\-–•]*(cevabın|cevabım|cevap|inanıyor|inanmıyor|emin değil)\s*:\s*", Plain | RegexOptions.IgnoreCase),
        Witness = new(@"(?<!\p{L})(gör(dü[mk]|müştü[mk]|müşüm|müşüz|müşlüğ\p{L}*|üyorum|üyoruz)|göz(üm|ümüz|lerim|lerimiz)(l?e|le|ün önünde)(?! gör(me|se))|şahit\p{L}*|şahid\p{L}*|tanığ?[ıi]?[ymk]\p{L}*|(ora|or|yanın)da(y)?dı[mk]"
            + @"|kendi(si|m)? (bana )?(söyledi|anlattı|dedi|itiraf)\p{L}*|(bana|bize) (\S+ )?(söyledi|anlattı|itiraf)\p{L}*|kulağımla)(?!\p{L})", Plain),
        Twice = new(@"(diyor|diyo|derler|deniyor)\p{L}*\W+(diye|diyen|demiş|diyor|diyo|derler|deniyor)", Plain),
        Doubts = new(@"(?<!\p{L})(bilm(em|iyor\p{L}*(?! mu)|eyiz)|bilem\p{L}*|bileyim|emin (değil|ol)\p{L}*|doğru mu(dur)?|gerçek mi|aslı (var|yok) mı|aslı astarı|belki|galiba|herhalde"
            + @"|acaba|sanırım|kim bilir|bakalım|bekleyip|ikna olma\p{L}*|kararsız\p{L}*|aklım ermez|şüphe(li|m var)\p{L}*|kuşku\p{L}*)(?!\p{L})", Plain),
        PassesOn = new(@"(?<!\p{L})(diyorlar|diyolar|derler|deniyor|söyleniyor|söylüyorlar|anlatıyorlar|konuşuluyor|konuşuyorlar|duydum|duymuştum|kulağıma geldi)(?!\p{L})", Plain),
        Affirms = new(@"(?<!\p{L})(ama (doğru|gerçek)(?! (mu|mi|değil))|inanıyorum|inandım(?! m[ıi])|inanırım(?! m[ıi])|doğru söylüyor\p{L}*|doğrudur|gerçekten (öyle|doğru)|yalan değil|şaka değil)(?!\p{L})", Plain),
        Certain = new(@"(?<!\p{L})(eminim|kesin(likle)?(?! (değil|bilm|bir şey|mi))|besbelli|şüphe[mn]? yok|kuşku[mn]? yok|şüphesiz|inan bana|haberin olsun|(duyma|bilm)\p{L}* m[ıiuü]\p{L}*|haberin yok mu|evet|elbette|tabii?)(?!\p{L})", Plain),
        Fillers = new(@"(?<!\p{L})(beyim|kardeş|kardeşim|yabancı|evladım|evet|valla|vallahi|işte|öyle|aynen|ben|bak|de|da|ya)(?!\p{L})", Plain),
        AsksBack = new(@"(?<!\p{L})(((duyma|bilm)\p{L}*|duydun|biliyor|haberin (yok|var)) m[ıiuü]\p{L}*|değil mi)(?!\p{L})", Plain),
        Questions = new(@"(?<!\p{L})m[ıiuü](yd\p{L}*|ym\p{L}*)?(?!\p{L})", Plain),
        Asked = new(@"\p{L}+ m[ıiuü](?!\p{L})", Plain),
        No = new(@"(?<!\p{L})(yok(tur|muş)?|değil\p{L}*|yalan\p{L}*|hayır)(?!\p{L})|(?<=\p{L})(?<!(?<!\p{L})(gö|e|u))m[ıiuü]yor"
            + @"|(?<=\p{L})m[ae](z|d[ıi]|m[ıi]ş|yaca|yece|yan|yen|yız|yiz|s[ıi]n|(dan|den)(?!\p{L}))|(?<=\p{L})(?<!(?<!\p{L})(ta|ha|i))m[ae]m(?!\p{L})", Plain),
        Rejects = new(@"(?<!\p{L})(olmaz|olamaz|olur mu|olacak (iş|şey)|inanm(am|ıyorum|a|ayın|az|adım|ıyor)|inanılmaz|inanılacak|inanay\p{L}*(?! mı,? inanma)|inandın mı|doğru değil|imk[aâ]nı yok|hadi or(a)?dan|akıl var|pes|inanır(ım|lar)? ?(mı\p{L}*)?|inansın"
            + @"|yalan(dır)?(?! (mı|değil|söylemez))|uydur\p{L}*|güldür\p{L}*|güler\p{L}*|saçma\p{L}*|hadi can\p{L}*|yok artık|daha neler|güya|sözde|masal\p{L}*|palavra\p{L}*|atıyorlar|atma"
            + @"|asılsız|aslı (yok|astarı yok)(?! mı)|mümkün değil|imkansız|imkânsız|akıl alacak|aklım almaz|aklım almıyor|kandır\p{L}*|külahıma|sanm(am|ıyorum)|alay\p{L}*|kimse (öyle )?(bir şey )?demiyor)(?!\p{L})", Plain),
        Denies = new(@"(?<!\p{L})(?<!(yalan|şaka|laf|iftira|uydurma|yeni|sürpriz|kesin|belli|emin|mu|mı|mi|mü|öyle) )değil(dir|miş)?(?!\p{L})(?! mi)|(?<!\p{L})de(miyor|medi)\p{L}*", Plain),
        Undecided = new(@"(?<!\p{L})(emin değil\p{L}*|doğru mu bil\p{L}*|kararsız\p{L}*)(?!\p{L})", Plain),
        Unheard = new(@"(?<!\p{L})(duymadım|haberim yok|bir şey bilmiyorum)(?!\p{L})", Plain),
        NobodySaysSo = new(@"(?<!\p{L})(?<!böylesini )(duymadım|duymamış\p{L}*|haberim yok)(?!\p{L})|(?<!\p{L})kimse(?!\p{L})[^.!?]*(?<!\p{L})(demiyor|demedi|demez|söyleme\p{L}+|söylemiyor|konuşm\p{L}+|bilmiyor|bilmez)(?!\p{L})", Plain)
    };

    public static readonly VoiceWords English = new()
    {
        Who = "You are {0}, who lives in a small village. You are talking to a stranger who visits the village.",
        Tempered = "Your temper: {0}.",
        Addresses = "Now and then you call the stranger “{0}”.",
        Rules = "Say one short sentence or two short ones in plain everyday English. Write only the words you say. Use no quotation marks. "
            + "Add nothing new, and do not talk as if you had seen it yourself. Do not repeat the examples, find your own words.",
        ExamplesTitle = "Examples (gossip: {0}):",
        Request = "Gossip: {0}\nYour attitude: {1}\nThe stranger asks: {2}\nYour answer:",
        FromWomen = "sir",
        FromMen = "friend",
        BeforeAddress = ", ",
        Attitudes = new Dictionary<AnswerKind, string>
        {
            [AnswerKind.Sure] = "believes it", [AnswerKind.Unsure] = "is not sure", [AnswerKind.Impossible] = "does not believe it"
        },
        Temper = VillagerTags.English.Where(one => one.Key is >= Tag.HotTempered and <= Tag.Skeptical).ToDictionary(one => one.Key, one => one.Value),
        Topics = new ExampleTopic[]
        {
            new("The mill wheel has broken", "the mill wheel has broken", "millwheel", "wheel"),
            new("The bridge has collapsed", "the bridge has collapsed", "bridge", "collaps")
        },
        Examples = new Dictionary<AnswerKind, ExampleLine[]>
        {
            [AnswerKind.Sure] = new ExampleLine[]
            {
                new(null, "Haven't you heard{a}? {X}!"),
                new(null, "Just so you know{a}, {x}."),
                new(null, "That's how it is{a}, {x}."),
                new(Tag.HotTempered, "{X}, what more do you want!"),
                new(Tag.Calm, "{X}, and that's that."),
                new(Tag.Talkative, "Oh, the things that happen here, {x}!"),
                new(Tag.Quiet, "{X}. That's all."),
                new(Tag.Proud, "Mark my words, {x}."),
                new(Tag.Humble, "Between you and me, {x}."),
                new(Tag.Stubborn, "Say what you like, {x}."),
                new(Tag.Skeptical, "I have thought it over, {x}.")
            },
            [AnswerKind.Unsure] = new ExampleLine[]
            {
                new(null, "They say {x}{a}, but I don't know if it's true."),
                new(null, "I heard that {x}{a}. I can't tell if there's anything to it."),
                new(null, "Maybe {x}{a}, maybe it's only talk."),
                new(Tag.HotTempered, "They say {x}, but how should I know!"),
                new(Tag.Calm, "They say {x}. We'll see."),
                new(Tag.Talkative, "Everybody talks about it, they say {x}. I wonder if it's true?"),
                new(Tag.Quiet, "They say {x}. I don't know."),
                new(Tag.Proud, "They say {x}, but I won't swear to it, I'm not sure."),
                new(Tag.Humble, "They say {x}, but who am I to know."),
                new(Tag.Stubborn, "They say {x}, but I'm not convinced yet."),
                new(Tag.Skeptical, "They say {x}. I'm not sure, somebody should ask around.")
            },
            [AnswerKind.Impossible] = new ExampleLine[]
            {
                new(null, "{X}? Don't make me laugh{a}."),
                new(null, "So {x}, they say{a}. Fairy tales."),
                new(null, "Oh come on{a}, {x}? Who would believe that!"),
                new(Tag.HotTempered, "{X}? Stop that nonsense!"),
                new(Tag.Calm, "They say {x}. That can't be."),
                new(Tag.Talkative, "The things they make up, {x}! What next!"),
                new(Tag.Quiet, "{X}? Impossible."),
                new(Tag.Proud, "You can't fool me, I don't believe that {x}."),
                new(Tag.Humble, "They say {x}. That's beyond belief to me."),
                new(Tag.Stubborn, "Say what you like, I don't believe that {x}."),
                new(Tag.Skeptical, "{X}? I won't believe it until I see it.")
            }
        },
        Small = text => text.Replace('’', '\'').ToLowerInvariant(),
        Label = new(@"^[\s\-–•]*(your answer|my answer|answer|believes it|is not sure|does not believe it)\s*:\s*", Plain | RegexOptions.IgnoreCase),
        Witness = new(@"(?<!\b(if|unless|until|till|before|when) )\b(i|we)('ve| have)? ((also|just|once|even|really|already) )?(saw|seen|watched|witnessed)\b"
            + @"|\bi was there\b|\b(he|she|they)('ve)? (himself |herself |themselves )?(told|confessed to|admitted to) me\b|\btold me (himself|herself|themselves)\b|\bwith my own ears\b", Plain),
        Twice = new(@"\b(they|people|some) say\W+(that )?(they|people|some) say\b|\bthey say\W+they say\b", Plain),
        Doubts = new(@"\b((don't|do not|wouldn't|can't|cannot) (really )?(know|tell|say)|not (so |really |quite |entirely )?(sure|certain|convinced)|maybe|perhaps|might|i wonder|who knows|who am i to know"
            + @"|how should i know|how would i know|we'll see|if (it's|that's|it is|there's)|is (it|that) true|hard to (say|tell)|no idea)\b", Plain),
        PassesOn = new(@"\b((they|people|some|folks|everybody|everyone) (say|says|talk|talks|are saying)|i('ve| have)? heard|word is|rumou?r has it|supposedly|apparently)\b", Plain),
        Affirms = new(@"\b(i believe (it|that|him|her|them)|(?<!(if|whether) )it's true(?! or)(?!\?)|it is true(?!\?)|not a (lie|joke))\b", Plain),
        Certain = new(@"\b((?<!not )(i'm|i am) (sure|certain)|(?<!not )(definitely|certainly|surely)|no doubt|believe me|trust me|just so you know|(haven't|didn't|don't) you (hear|heard|know)|yes|of course|indeed)\b", Plain),
        Fillers = new(@"\b(sir|friend|stranger|yes|oh|well|a|an|the|is|has|have|that|it)\b", Plain),
        AsksBack = new(@"\b((haven't|didn't|don't) you (hear|heard|know)|no (doubt|wonder))\b", Plain),
        Questions = new(@"(?!)", Plain),
        Asked = new(@"(?!)", Plain),
        No = new(@"\b(\w+n't|not|never|no|nobody|nothing|none|cannot|lies?|lying|liar|false|untrue)\b", Plain),
        Rejects = new(@"\b((don't|do not|won't|can't|cannot|wouldn't|never) (ever )?believe|(can't|cannot|couldn't|could not|won't) (possibly )?be\b(?! sure)|impossible|nonsense|rubbish|fairy tales?|make me laugh|laughable"
            + @"|ridiculous|absurd|who would believe|who believes|beyond belief|unbelievable|come on|fool me|fools?|made up|make up|making (it |that |this )?up|makes? things up|a lie|lies|no way|not true|isn't true"
            + @"|what next|joking|kidding|not buying|thousand years|how could that be|likely story|nobody says)\b", Plain),
        Denies = new(@"\b(doesn't|does not|didn't(?! (you|hear it from))|did not|((isn't|is not|it's not|wasn't|was not)(?! (it\b|that\b|sure|certain|clear|known|(a |just )?(lie|joke|rumou?r|gossip|talk))))|hasn't(?! been (proven|shown))|has not|never(?! mind| lie))\b", Plain),
        Undecided = new(@"\b(not (so |really |quite )?(sure|certain)|don't know (if|whether)|can't tell)\b", Plain),
        Unheard = new(@"\b(haven't|have not|never) heard\b(?!\W*(you\b|\?))", Plain),
        NobodySaysSo = new(@"\b(haven't|have not|never) heard\b(?!\W*(you\b|such\b|anything so\b|\?))|\b(nobody|no one)\b( \w+)? (says?|said|saying|talks?|talking|knows)\b", Plain)
    };
}
