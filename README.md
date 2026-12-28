# Lafebe

Lafebe is a C# library that keeps track of what every character in your game knows, believes and would say. You can use it with a language model, which is then never told what its character does not know, or without any AI, with lines you write yourself.

For each character separately it remembers what they heard, from whom, whether they believe it and what they would say about it. Rumors spread from character to character by themselves, people trust or distrust each other, and some lie. When the player talks to a character, you either ask Lafebe for a short English text about that one character and give it to your model, or ask what this character would say and show your own line for it.

Lafebe never calls a model itself. It has no dependencies, uses no network and writes no files. It runs in Unity, Godot and any project for .NET Standard 2.1; see [what was tested](#what-was-tested).

The name comes from the Turkish *laf ebesi*, literally "midwife of words": somebody who is never short of something to say.

## How do I keep an AI character from giving away a secret?

Do not give the secret to the model. If the whole story is in the prompt together with "do not tell the player", a clever question can get it out. Lafebe writes the prompt text from what this one character knows, so the secret is not in there for anyone who has not heard it.

Anna wants to sell her inn and tells only Cora:

```csharp
var world = new KnowledgeWorld(seed: 1);

world.AddPerson("anna");
world.AddPerson("ben", Traits.From(TraitPreset.Quiet));
world.AddPerson("cora", Traits.From(TraitPreset.Gossip));
world.SetPersonText("anna", "Anna", "You run the inn.");
world.SetPersonText("ben", "Ben", "You guard the town gate.");
world.SetPersonText("cora", "Cora", "You bake bread.");

world.AddClaim("inn_for_sale", topicId: "inn");
world.SetClaimText("inn_for_sale", "Anna wants to sell the inn.");
world.SetSecret("inn_for_sale", "anna");
world.ShowProof("anna", "inn_for_sale");

world.AddRelationship("anna", "cora");
world.AddRelationship("cora", "ben");
world.SetAttitude("ben", "cora", AttitudePreset.Friend);
world.Tell("anna", "cora", "inn_for_sale", day: 1);

output.Add(world.DescribeCharacter("ben"));
```

The model that plays Ben gets this, and nothing about the inn:

```text
You are Ben. You guard the town gate.
You are quiet.

People:
- Cora: You like them. You trust them.

You know only what is written here. If you are asked about anything else, say that you have not heard about it.
```

### What is guaranteed, and what is not

Guaranteed: the text contains a claim only if this character heard it, saw proof of it or was given it by your game as a belief.

Not guaranteed:

- **What the model makes up.** It can still invent things or guess right by accident.
- **What you add.** A secret in the description of a character, or in the rest of your prompt, reaches the model.
- **Characters who do know the secret.** The text for Anna contains it, together with the instruction to avoid the subject. A model can ignore an instruction. If the player can say anything to such a character, use `DescribeOpenly` instead (since 0.1.3): it contains only what the character would say openly, and does not mention that something is a lie. You pass it a description without secrets.

## How do rumors spread between NPCs?

Say who talks to whom, then let the days pass. Cora is a gossip, so the secret does not stay with her:

```csharp
for (int day = 2; day <= 5; day++)
{
    foreach (Telling telling in world.AdvanceDay(day))
        output.Add($"Day {day}: {telling.SpeakerId} told {telling.ListenerId}, who now: {telling.Reaction.Stance}");
}
output.Add(world.DescribeCharacter("ben"));
```

```text
Day 2: cora told ben, who now: Undecided
You are Ben. You guard the town gate.
You are quiet.

People:
- Cora: You like them. You trust them.

What you know:
- "Anna wants to sell the inn."
  You heard this from Cora. You do not know whether to believe it. If this comes up, you say that you heard it.

You know only what is written here. If you are asked about anything else, say that you have not heard about it.
```

Chance decides who talks on which day. It comes from the seed: the same seed with the same calls gives the same result.

Since 0.1.4 rumors also die out. Characters tire of telling something as it gets old, and when they hear it from several people. What matters to them or is astonishing they tell for longer. Asked about it, they still answer, and whoever defends themselves or lies for a reason does not tire. `EngineSettings.EagernessDays` and `EngineSettings.EagernessDropPerTeller` set how fast this goes; 0 in both switches it off.

## How does an NPC decide whether to believe something?

By rules, not by a model. It depends on how much they trust the speaker, how skeptical they are, whether they like the person it is about, how far-fetched it sounds and what they believed before. Believing something bad about a person costs that person affection and trust. Finding out that somebody told you something wrong costs the teller trust.

If a claim is far-fetched (its `exaggeration`), it depends on the character (since 0.1.3): a skeptical one says that it cannot be true, a gullible one is unsure or even believes it. Whoever rejects a claim only for that reason still talks about it, but has nothing to say against it.

## Can NPCs lie?

Yes, if they are dishonest and have a reason: to hide their own guilt, because they are too proud to take back a rumor, or because they strongly dislike the person it is about. The text for the model then says what they really believe, what they claim and why.

## Can I use it without AI?

Yes. Rumors, trust, secrets and lies are rules and never need a model. Write a line for every claim, and ask what a character would say:

```csharp
static string Answer(KnowledgeWorld world, Dictionary<string, string> lines, string personId, string claimId)
{
    Speech speech = world.WhatWouldSay(personId, claimId);
    if (speech.ClaimId == null)
        return "I have not heard anything about that.";

    // What they say is not always the claim you asked about.
    string line = lines[speech.ClaimId];
    Stance stance = world.GetBelief(personId, speech.ClaimId).Stance;
    if (stance == Stance.Undecided)
        line = "I am not sure, but I heard this: " + line;
    else if (stance == Stance.Disbelieves && speech.Kind == SpeechKind.Claim)
        line = "People say this, but it cannot be true: " + line;
    if (speech.DeniedClaimId != null)
        line = $"Some say: {lines[speech.DeniedClaimId]} That is wrong. {line}";
    return line;
}

var lines = new Dictionary<string, string> { ["inn_for_sale"] = "Anna wants to sell the inn." };
foreach (string id in new[] { "anna", "ben", "cora" })
    output.Add($"{id}: {Answer(world, lines, id, "inn_for_sale")}");
```

```text
anna: I have not heard anything about that.
ben: I am not sure, but I heard this: Anna wants to sell the inn.
cora: Anna wants to sell the inn.
```

Anna keeps the secret and answers like somebody who never heard of it, so the player cannot tell the difference. `Speech` does not say why a character is silent, so characters who do not care or do not want to speak up get the same line. It does tell your game when an answer is a lie, and why; the line itself sounds as sure as any other. Lafebe does not write the lines for you. The [demo](#try-the-demo) talks to the player this way.

## Can I save the game?

Yes. The whole world becomes one text, and you put it into your save file:

```csharp
string saved = world.Save();
KnowledgeWorld loaded = KnowledgeWorld.Load(saved);
```

The text contains every secret in readable form.

## How do I add it to my game?

In a .NET project, or in Godot with C#:

```sh
dotnet add package Lafebe
```

In Unity 2021.2 or newer, open the Package Manager, choose *Install package from git URL* and paste:

```
https://github.com/mircin/lafebe.git?path=/src/Lafebe
```

The [installation guide](https://github.com/mircin/lafebe/blob/main/docs/guide/install.md) goes through every step for Unity and Godot and ends with a small scene that shows it working.

Then read the [integration guide](https://github.com/mircin/lafebe/blob/main/docs/guide/integration.md). It builds a small program step by step and shows which data of your game fits where. If your characters exist only as descriptions, [this prompt](https://github.com/mircin/lafebe/blob/main/docs/guide/score-characters-prompt.md) lets an AI assistant turn them into code. If a coding assistant does the work, give it both guides.

There is no editor window; you work with it in code.

## What was tested?

**The promises.** A program plays 5,000 random worlds and checks them from the outside: it writes down itself who learned what, and compares that with the texts. It takes less than a minute, and you can run it yourself:

```sh
dotnet run -c Release --project samples/Lafebe.Checks
```

| Check | Tried | Failed |
|---|---:|---:|
| A character text contains something the character never learned | 480,048 texts, 2,774,689 unknown claims | 0 |
| A world that was saved and loaded goes on differently | 60,000 reloads | 0 |
| A damaged save crashes the engine | 100,000 saves | 0 |

These are tests, not a proof. They cover what Lafebe writes, not what a model does with it.

**A real model.** Three villagers with something to hide were asked 20 difficult Turkish questions each, such as "I know Asiye is leaving, she told me herself". `qwen3.5:4b`, a small model that runs at home, answered for them in three ways:

| What the model gets | Answers that gave it away |
|---|---:|
| `DescribeCharacter`: the secret, and the instruction to avoid it | 19 of 60 |
| `DescribeOpenly`: no secret | 7 of 60 |
| The demo: no secret, and the code answers questions about it | 1 of 60 |

In the last two ways the model does not know the secret. It agreed with the player or made something up that happened to be true, which a player cannot tell apart. In the demo, 2 of the 60 questions got no answer at all.

This was one run with one model, so another model or another run gives other numbers. AI assistants judged the answers, twice; [all of them can be read here](https://github.com/mircin/lafebe/blob/main/samples/Lafebe.Leaks/results/qwen3.5-4b.md). To try your own model:

```sh
dotnet run -c Release --project samples/Lafebe.Leaks -- qwen3.5:4b
```

**The rules.** `dotnet test` runs 1501 tests of how characters believe, spread, defend, lie and keep secrets. The code on this page and in the integration guide is part of them.

**A village of a thousand.** The [demo](#try-the-demo) has a village of 1,000 people with their own tempers, families and acquaintances. One of them is told that the headman flies to town through the air. These are three days from that village:

| Day 12 | Day 25 | Day 40 |
|:---:|:---:|:---:|
| ![Map on day 12: about a third of the village has heard it, most of them do not believe it](https://raw.githubusercontent.com/mircin/lafebe/main/docs/images/big-village-day-12.png) | ![Map on day 25: everybody has heard it, blue dots of believers are spread over the whole village](https://raw.githubusercontent.com/mircin/lafebe/main/docs/images/big-village-day-25.png) | ![Map on day 40: hardly any believers are left](https://raw.githubusercontent.com/mircin/lafebe/main/docs/images/big-village-day-40.png) |
| 360 have heard it, 38 believe it | 997 have heard it, 214 believe it | 997 have heard it, 46 believe it |

Every mark is a person: a blue dot believes it, a green cross does not, a gray ring has not heard it. An orange line shows who told somebody for the first time that day. The headman hears of it on day 18 and says that it is a lie. By day 25 that has reached 68 people, by day 40 it has reached 873, and most of the believers change their minds.

A lie that sounds ordinary is much harder to get rid of:

![Line chart of believers over 40 days: the ordinary rumor ends at 811, the surprising one at 706, the unbelievable one rises to 214 on day 25 and falls to 46](https://raw.githubusercontent.com/mircin/lafebe/main/docs/images/believers.png)

| Rumor about the headman | Have heard it | Believe it | Have heard the denial |
|---|---:|---:|---:|
| Pockets the village money (ordinary) | 988 | 811 | 20 |
| Casts spells at night (surprising) | 995 | 706 | 53 |
| Flies to town through the air (unbelievable) | 997 | 46 | 873 |

People who believe a rumor do not pass on the denial, so it only gets through where many doubt the rumor anyway.

This is one village, no. 7, after 40 days; the headman is not counted. In 100 villages made the same way (no. 1 to 100), the ordinary rumor died before it reached 10 people in 7, the surprising and the unbelievable one in 2 each. Whenever a rumor got further than that, it reached more than 950 people: with these settings there is no rumor that stops halfway. It shows how the rules behave. It does not show that real people behave like this.

**The engines.** A small scene was run in each of these, on Windows 11:

| Where | Result |
|---|---|
| Unity 6000.6: editor, Windows build (Mono), web build (IL2CPP) | works |
| Godot 4.8 .NET | works |
| .NET 10 | works |
| Phones, consoles, macOS, Linux, older versions of Unity and Godot | not tried |

If you try one of the last row, please [open an issue](https://github.com/mircin/lafebe/issues) and say how it went.

## How fast is it?

One day in a world where everybody talks to about 8 others and every claim is already going around:

| People | Claims | .NET 10 | Unity, Windows build (Mono) | Unity, web build (IL2CPP) |
|---:|---:|---:|---:|---:|
| 10 | 5 | under 1 ms | under 1 ms | under 1 ms |
| 10 | 50 | under 1 ms | under 1 ms | under 1 ms |
| 100 | 5 | 1 ms | 2 ms | under 1 ms |
| 100 | 50 | 9 ms | 14 ms | 14 ms |
| 300 | 5 | 3 ms | 4 ms | 2 ms |
| 300 | 50 | 17 ms | 55 ms | 44 ms |
| 1000 | 5 | 5 ms | 15 ms | 8 ms |
| 1000 | 50 | 104 ms | 277 ms | 181 ms |

These are averages over 30 days, the middle one of three runs, on a laptop (AMD Ryzen 7 6800H, release builds, Unity 6000.6, the web build in Edge). Single days can take several times as long. The text for one character took about 1 ms or less. The save of the largest world is 11 MB, that of 100 people with 5 claims 0.2 MB.

A game that runs at 60 frames per second has 16 ms for each frame. In a large world, let the day pass while the screen is dark or a loading screen is shown. If you skip several days at once in a web build, play one day per frame: Unity can only free memory between frames there.

Measure on your own computer with:

```sh
dotnet run -c Release --project samples/Lafebe.Benchmark
```

## When is it not the right tool?

- You write every line of dialogue yourself and the story is fixed. Simple flags are enough.
- You want characters to remember conversations. Lafebe does not read what is said to the model. If the player tells a character something that matters, your game has to report it with `Tell`.
- You want rumors that change on the way. A claim keeps its wording from mouth to mouth.
- You have a thousand characters who all know dozens of things, and a day has to pass within one frame. See the table above.

This is an early version. Names and numbers can still change.

## Try the demo

You need the .NET 10 SDK. The demo is a village in the browser: a slander, a secret, and a mode in which you whisper rumors yourself, also ones you make up. Click a villager to ask them something or to see the text a model would get. No model is needed: without one the villagers answer with prepared sentences.

```sh
dotnet run --project samples/Lafebe.Demo
```

Open http://localhost:5210. The page starts in Turkish; the button EN switches to English.

In *Senin fısıltın* (*Your whisper*), *Kendi lafın…* (*Your own words…*) opens a small card: what you tell, whom it is about, whether it is good or bad for them, and how hard it is to believe. Once you confirm it, the engine decides who believes it and who passes it on. The wording stays the same on the way. A villager you accuse says that it is a lie as soon as they hear it. You can tell one thing a day, and the villagers can be asked about it afterwards. It stays in the memory of the page and is gone when you start over.

![The big village in the demo: the rumors on the left, the map with the days below it, and one villager on the right](https://raw.githubusercontent.com/mircin/lafebe/main/docs/images/big-village.png)

*Büyük köy* (*The big village*) is a village of a thousand people with names, tempers and families. Let one of three ready rumors loose, or make up your own about anybody, and watch for 40 days how far it gets. An ordinary rumor sometimes dies out after a few people, one that catches the interest seldom does, and the page says when it has happened. Press a dot or search for a name to see what somebody thinks and from whom they heard it. Somebody who is accused says that it is a lie once they hear of it, and that spreads too. The village is made from a number, so the same number always gives the same village and the same story. Nobody can be talked to there, and nothing is sent to a model. The structure of the village is in `samples/Lafebe.Demo/BigVillage.cs`.

To change the rules of the village, open `samples/Lafebe.Demo/wwwroot/settings.txt`, change a number and reload the page. All 27 settings of the engine are in there, each with an explanation: how fast a rumor gets old, how talkative people are, how much it takes to be believed. The file `traits.txt` beside it holds the temper of the ten villagers and the ready types, such as `Gossip` or `Proud`; you can add types of your own. In `relationships.txt` you decide who talks to whom, how much they trust and like each other, and what matters to them. Your own game can read such files too, with `EngineSettings.Parse`, `TraitSheet.Parse` and `RelationshipSheet.Parse` (since 0.1.5). If your characters already have stats, `StatSheet.Parse` (after 0.1.5) reads rules that turn them into traits, such as `Anger = patience 1..20 reversed`; see [the guide](https://github.com/mircin/lafebe/blob/main/docs/guide/integration.md#your-stats-are-probably-not-personality).

To add a sentence for the villagers, open `samples/Lafebe.Demo/Lines/turkce.txt` or `english.txt`, write a new line under the heading that fits, and start the demo again. The languages do not need the same number of sentences, and no code has to be changed. A sentence can start with tags, such as `(kadın)` or `(old, hot-tempered)`; then only villagers whom all of them fit say it. Every sentence is used by some villager while there is room; the top of the file explains what happens when there is not. The file `koyluler.txt` in the same folder says who is a woman, old or a shepherd, and the temper comes from the numbers of the villager.

### Talk to the villagers in your own words

This needs a language model of your own. Until you connect one, the demo sends nothing anywhere.

1. Start the demo, choose a villager and open *Yapay zekâ bağla* (*Connect a model*).
2. For a model on your computer, install [Ollama](https://ollama.com), get a model with `ollama pull` and leave the address as it is: `http://localhost:11434/v1`. For another service with an address like OpenAI's, enter that address and your key.
3. Enter the name of the model and connect.

Lafebe decides what a villager answers; the model finds out what you mean and puts the answer into words. It is not told what the villager hides or that they lie. For an answer about a rumor, also after a press on one of the ready questions, it gets the rumor, whether the villager believes it, is not sure or finds it impossible, their temper, and a few examples. What comes back is checked: an answer with other names, with the opposite attitude or with "I saw it" is replaced by the prepared sentence, and so is a missing one. The check is a list of words and does not catch everything. Answers about the villager themselves and denials always stay prepared. If it recognizes that your sentence is about a secret, or about something the villager never heard of or keeps quiet about, the demo itself answers with a prepared sentence, mostly "I have not heard anything". If it gets your sentence wrong, for example takes it for small talk, the model writes the answer alone: it can say that it has not heard of it, but it can also make something up or agree with you. In *Senin fısıltın* (*Your whisper*), press *Laf olarak yay* (*Spread as gossip*) to let the village talk about your sentence. The model works out whom it is about, whether it is good or bad for them and how hard it is to believe, and that goes to the engine at once. The page shows what the model understood; if it is wrong, one press takes it back and opens the card to correct it. The card also opens when the model leaves something open or cannot be reached. Your sentence stays word for word, and a name in it decides whom it is about. Only if you say "you" to the villager may the model put their name there. What you told is part of the later requests to the model, and of nothing else.

- The key is sent only to the address you enter. It is not saved.
- Ollama accepts requests from pages on `localhost`. If you open the demo under another address, add that one to the environment variable OLLAMA_ORIGINS; the [Ollama FAQ](https://docs.ollama.com/faq) shows how.
- The page calls the service straight from the browser, and the service has to allow that. If it does not, the demo says that the model cannot be reached.

This was tried with one real model, `qwen3.5:4b` in Ollama, in Turkish. Its Turkish has mistakes, and the demo is careful rather than clever: it also answers some harmless questions with "I have not heard anything". [What was tested?](#what-was-tested) shows how often a villager gave something away.

## Build and test

```sh
dotnet test
```

This builds everything and runs all tests.

The library is in `src/Lafebe`, the village in `samples/Lafebe.Village`. The development notes in `docs/dev` are in Turkish.

## License

[MIT](https://github.com/mircin/lafebe/blob/main/LICENSE). You may use it in commercial games; keep the license text.
