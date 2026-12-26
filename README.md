# Lafebe

Lafebe is a C# library that keeps track of what every character in your game knows, so that the language model playing a character is never told what that character does not know.

For each character separately it remembers what they heard, from whom, whether they believe it and what they would say about it. Rumors spread from character to character by themselves, people trust or distrust each other, and some lie. When the player talks to a character, you ask Lafebe for a short English text about that one character and give it to your model.

Lafebe never calls a model itself. It has no dependencies, uses no network and writes no files.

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
- **Characters who do know the secret.** The text for Anna contains it, together with the instruction to avoid the subject. A model can ignore an instruction.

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

## How does an NPC decide whether to believe something?

By rules, not by a model. It depends on how much they trust the speaker, how skeptical they are, whether they like the person it is about, how far-fetched it sounds and what they believed before. Believing something bad about a person costs that person affection and trust. Finding out that somebody told you something wrong costs the teller trust.

## Can NPCs lie?

Yes, if they are dishonest and have a reason: to hide their own guilt, because they are too proud to take back a rumor, or because they strongly dislike the person it is about. The text for the model then says what they really believe, what they claim and why.

## Can I save the game?

Yes. The whole world becomes one text, and you put it into your save file:

```csharp
string saved = world.Save();
KnowledgeWorld loaded = KnowledgeWorld.Load(saved);
```

The text contains every secret in readable form.

## How do I add it to my game?

Lafebe is not on NuGet. Clone it next to the folder of your game, not into it, and reference the project from there:

```sh
git clone https://github.com/mircin/lafebe ../lafebe
dotnet add YourGame.csproj reference ../lafebe/src/Lafebe/Lafebe.csproj
```

Or build the DLL with `dotnet build ../lafebe/src/Lafebe -c Release` and take it from `../lafebe/src/Lafebe/bin/Release/netstandard2.1`.

Then read the [integration guide](docs/guide/integration.md). It builds a small program step by step and shows which data of your game fits where. If your characters exist only as descriptions, [this prompt](docs/guide/score-characters-prompt.md) lets an AI assistant turn them into code. If a coding assistant does the work, give it the guide.

**Unity and Godot:** the library is written for .NET Standard 2.1 and C# 9 so that it fits Unity, but nobody has run it inside Unity or Godot yet. There is no plugin and no editor window.

## When is it not the right tool?

- You write every line of dialogue yourself and the story is fixed. Simple flags are enough.
- You want characters to remember conversations. Lafebe does not read what is said to the model. If the player tells a character something that matters, your game has to report it with `Tell`.
- You want rumors that change on the way. A claim keeps its wording from mouth to mouth.
- You have hundreds of characters. The largest world so far is the sample village with ten people and a stranger; speed was not measured beyond that.

This is an early version. Names and numbers can still change.

## Try the demo

You need the .NET 10 SDK. The demo is a village in the browser: a slander, a secret, and a mode in which you whisper rumors yourself. Click a villager to see the text the model would get.

```sh
dotnet run --project samples/Lafebe.Demo
```

Open http://localhost:5210. The page starts in Turkish; the button EN switches to English.

## Build and test

```sh
dotnet test
```

This builds everything and runs all tests. The code on this page is one of them.

The library is in `src/Lafebe`, the village in `samples/Lafebe.Village`. The development notes in `docs/dev` are in Turkish.

## License

[MIT](LICENSE). You may use it in commercial games; keep the license text.
