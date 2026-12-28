# Add Lafebe to your game

Lafebe remembers what every character in your game heard, what they believe and what they would say. Rumors travel from character to character on their own, some people believe them, and some lie. At any moment you can get a text about one character that contains only what this character knows, and give it to a language model.

The engine itself never calls a language model, never uses the network and never reads or writes files. It is a C# library for .NET Standard 2.1 without other packages. How to add it to Unity, Godot or another .NET project is in the [installation guide](install.md).

This guide builds one small program, step by step. Put `using Lafebe;` at the top. `log` is a list of strings here; in your game, show the lines however you like.

The story: a horse is missing. The player tells Tom, who runs the tavern, that Finn sold it. In truth, wolves took it.

## 1. Create the world

```csharp
var world = new KnowledgeWorld(seed: 1);
```

The same seed with the same calls always gives the same result, on every machine.

## 2. Add the people

Everybody has six traits from 0 to 100. A trait you do not set is 50, which means nothing special.

| Trait | Low | High |
|---|---|---|
| `Skepticism` | believes people they trust | words hardly convince them |
| `Stubbornness` | changes their mind quickly | from 70 on, refuses proof the first time if they believe the opposite |
| `Anger` | reacts with less intensity | reacts with more intensity |
| `Talkativeness` | rarely passes on what they heard | tells everyone; from 60 on, cannot keep a secret |
| `Pride` | does not lie to save face | from 70 on, repeats their old rumor although they know better, if they are also dishonest |
| `Honesty` | below 40, lies when there is a reason | from 70 on, defends even people they dislike |

`Anger` changes only two things: the number in `Reaction.Intensity` (see step 6) and the word in the character text. What an angry character does is up to your game.

You do not have to think in numbers. `Traits.From` combines ready-made characteristics. Each one sets a single trait, to 75 or to 25: `Skeptical` or `Gullible`, `Stubborn` or `OpenMinded`, `HotTempered` or `Calm`, `Gossip` or `Quiet`, `Proud` or `Humble`, `Honest` or `Dishonest`. The order does not matter, and you can change any number afterwards. Two opposites together are an error.

```csharp
world.AddPerson("tom", Traits.From(TraitPreset.Gossip, TraitPreset.Gullible));
world.AddPerson("greta", Traits.From(TraitPreset.Dishonest, TraitPreset.Proud));

Traits mara = Traits.From(TraitPreset.Honest);
mara.Stubbornness = 65;
world.AddPerson("mara", mara);

// Finn has a patience of 3 on a scale of 1 to 20. Little patience means a lot of anger.
Traits finn = new Traits();
finn.Anger = StatConverter.ToPercent(3, min: 1, max: 20, inverted: true);
world.AddPerson("finn", finn);

world.AddPerson("player");
```

You can also keep everybody in one text file (since 0.1.5). `TraitSheet.Parse(text)` reads lines such as "Greta: Dishonest, Pride = 80". A line such as "type Grump: Anger = 80, Pride = 70" adds a characteristic of your own. For every name in `sheet.Names`, `sheet[name]` gives you the traits for `AddPerson`. A wrong line gives a `FormatException` that says which one it is and why. [The file of the demo](https://github.com/mircin/lafebe/blob/main/samples/Lafebe.Demo/wwwroot/traits.txt) shows how it looks.

The player is a person too, so that people can hear something from them.

**Careful:** if you connect the player with `AddRelationship` in the next step, the engine also speaks for the player and tells others what the player heard. So leave the player out. If you want people to come to the player with news, connect them and set the player's `Talkativeness` to 0.

### Your stats are probably not personality

Strength, level or charisma say what a character *can* do. The traits say how a character *behaves*. A strong character is not more honest, and a charming one may lie or not. So do not turn a stat into a trait only because both are numbers.

| What your game has | What it can become |
|---|---|
| a personality value, such as patience, temper or loyalty to the truth | a trait, with `StatConverter.ToPercent` |
| a relationship or reputation value between two characters | `SetTrust` or `SetAffection`, with `StatConverter.ToPercent` |
| a relationship type, such as family or enemy | `SetAttitude` |
| faction, guild or home town | who talks to whom: `AddRelationship` |
| job, quest or interest | how much a topic matters: `SetImportance` |
| strength, health, level, charisma | nothing |

`StatConverter.ToPercent(value, min, max)` brings a whole number from your own range to 0-100. With `inverted: true` the lowest value gives 100. A value outside the range is an error, so a wrong range does not go unnoticed.

With many characters, write the rules once and let the engine apply them (since 0.2.0). They stand in a text file of your game:

```ini
Stubbornness = willpower 1..20
Anger = patience 1..20 reversed          # little patience means a lot of anger
Honesty = karma -100..100

class Thief: Dishonest, Quiet
class Priest, Monk: Honest, Pride = 30
faction Free Folk: Skeptical
```

A line with a range takes a trait from a stat. The other lines are for what is not a number. The first word is your own: class, job, faction, whatever your game has. Read the rules once, then ask for the traits of each character:

```csharp
// Rules for all characters, usually from a file, and the stats of one of them.
StatSheet rules = StatSheet.Parse("Anger = patience 1..20 reversed \n class Thief: Dishonest, Quiet");
var stats = new Dictionary<string, int> { ["patience"] = 3 };
var groups = new Dictionary<string, string> { ["class"] = "Thief" };
world.AddPerson("wren", rules.TraitsOf(stats, groups));
```

With the longer rules above and a willpower of 14, a patience of 3 and a karma of -60, a thief of the Free Folk gets a stubbornness of 68, an anger of 89, an honesty of 20, a talkativeness of 25 and a skepticism of 75. The honesty comes from the karma: a stat counts more than a group, because it belongs to this one character. If two groups set the same trait, the line further down counts. What no rule speaks of is 50.

A character needs every stat and every group the rules name; `Stats` and `Groups` list them. A missing one is an error, and so is a stat outside its range. For somebody without a faction, give any other word, such as "none". **Careful:** a value that no rule knows is no error, because not every class needs a rule. If a rule says "Theif", thieves stay average without a word. To find such mistakes, compare `ValuesOf("class")` with the classes of your game. Capital letters do not matter. If your stats have a fraction, multiply them first: 0.35 on a scale from 0 to 1 becomes 35 on a scale from 0 to 100.

The traits do not follow the stats by themselves. When a stat changes, tell the engine (since 0.2.0):

```csharp
// Later in the game Wren has become patient.
stats["patience"] = 18;
world.SetTraits("wren", rules.TraitsOf(stats, groups));
```

From then on the character talks, lies and judges what they hear according to the new traits. What they already believe and whom they trust stays as it is; only a far-fetched claim they rejected can become one they are not sure about, if they are less skeptical now. Old rumors do not come back to life: somebody who becomes talkative spreads what they hear from now on, and tells older things only when asked. To change only one trait, take the current ones with `GetTraits`, change the number and give them back with `SetTraits`.

If you only have descriptions in words, your AI assistant can score them: see [Let an AI score your characters](#let-an-ai-score-your-characters).

## 3. Connect them

```csharp
// Who regularly talks to whom. This works in both directions.
world.AddRelationship("tom", "greta");
world.AddRelationship("tom", "mara");
world.AddRelationship("greta", "mara");
world.AddRelationship("mara", "finn");

// What one person feels for another. This works in one direction only.
world.SetAttitude("greta", "tom", AttitudePreset.CloseFriend);
world.SetAttitude("greta", "finn", AttitudePreset.Enemy);
world.SetAttitude("mara", "finn", AttitudePreset.Family);
world.SetAttitude("tom", "player", AttitudePreset.Friend);
world.SetTrust("mara", "greta", 35);
```

Trust is how much a person believes the words of the other. Affection is how much they like them. They are separate: you can love somebody and not believe a word they say. If you set nothing, both are 50.

This can also stand in a text file (since 0.1.5):

```ini
greta <-> tom: Trust = 60/90      # they talk; greta trusts tom 60, tom trusts greta 90
greta -> finn: Enemy              # only what greta feels
greta: horse = 80                 # how much a topic matters to her
```

`RelationshipSheet.Parse(text).ApplyTo(world)` does the rest, once everybody was added. If the names in the file are not your ids, go through `Talks`, `Feelings` and `Importance` yourself. [The file of the demo](https://github.com/mircin/lafebe/blob/main/samples/Lafebe.Demo/wwwroot/relationships.txt) explains the lines.

| `AttitudePreset` | Trust | Affection |
|---|---|---|
| `Family` | 75 | 90 |
| `CloseFriend` | 85 | 80 |
| `Friend` | 70 | 70 |
| `Acquaintance` | 50 | 50 |
| `Rival` | 30 | 30 |
| `Enemy` | 10 | 10 |

A preset is only a starting point. The numbers change while the game runs, for example when somebody is caught lying. Read them with `GetTrust` and `GetAffection`.

## 4. Add what can be said

A claim is one sentence that people can tell each other. The engine does not know whether it is true.

```csharp
world.AddClaim("finn_sold_horse", "horse", "finn", Tone.Bad);
world.AddClaim("wolves_took_horse", "horse");
world.AddContradiction("finn_sold_horse", "wolves_took_horse");

// How much the topic matters to somebody. Below 20 they ignore it.
world.SetImportance("finn", "horse", 100);
world.SetImportance("mara", "horse", 80);
```

The first claim is about Finn and speaks badly of Finn, so people who like Finn find it harder to believe. The contradiction tells the engine that both cannot be true. It never guesses that on its own.

`AddClaim` can also take an `exaggeration` (the higher, the harder to believe; since 0.1.3, skeptical people reject such a claim and gullible ones may still believe it) and a `believability` (the higher, the less skepticism matters). `SetSecret` makes a claim somebody's secret.

## 5. Tell the engine what happens

Call `Tell` whenever somebody tells somebody something in your game, and `ShowProof` when somebody sees it with their own eyes. `SetBelief` is for what a person already thinks at the start.

```csharp
// Mara heard the wolves that night.
world.SetBelief("mara", "wolves_took_horse", 80);

world.Tell("player", "tom", "finn_sold_horse", day: 0);
```

## 6. Let the days pass

`AdvanceDay` lets people talk to each other for one day and returns what was said. Call it once for each day in your game.

```csharp
for (int day = 1; day <= 3; day++)
{
    foreach (Telling telling in world.AdvanceDay(day))
        log.Add($"Day {day}: {telling.SpeakerId} > {telling.ListenerId}: {telling.ClaimId}, {telling.Reaction.Stance}, {telling.Reaction.Intensity}");
}
```

```text
Day 1: tom > greta: finn_sold_horse, Believes, 37
Day 2: tom > mara: finn_sold_horse, Disbelieves, 60
Day 2: greta > mara: finn_sold_horse, Disbelieves, 60
Day 3: mara > finn: wolves_took_horse, Undecided, 94
Day 3: mara > tom: wolves_took_horse, Undecided, 37
```

The last two values are the reaction: what the listener thinks of the claim now, and how heated they are, from 0 to 100. `Reaction.Intensity` grows with `Anger` and with how much the topic matters to them. Use it to choose an animation or a tone of voice. `Tell` and `ShowProof` return a `Reaction` too.

Why it went this way: Greta hates Finn and trusts Tom, and therefore believes it at once. Mara does not, and defends Finn from the next day on. Whoever defends somebody also mentions the accusation; `telling.DeniedClaimId` holds it.

Since 0.1.4 people tire of a rumor. With the default settings somebody tells an ordinary one for three days, one that matters a lot to them for six, and an exaggerated one for longer still; every further person they hear it from makes them less eager. `WhatWouldSay` does not change with that: whoever is asked still answers. If rumors die out too soon in your game, raise `EagernessDays` in the `EngineSettings`. With `EagernessDays` and `EagernessDropPerTeller` at 0 people never tire. The age comes from the numbers you give to `AdvanceDay` and `Tell`: if your game jumps from day 3 to day 10, rumors are seven days older and may be dead without a word. To let the time in between count, call `AdvanceDay` for each day. `MightTalk` tells you whether somebody still has something to say by themselves.

To keep all numbers in one file, let the engine read them from a text (since 0.1.5): `new KnowledgeWorld(EngineSettings.Parse(text))`. A line looks like `EagernessDays = 5`, what follows a `#` is a comment, and a setting that is not named keeps its default. A wrong line gives a `FormatException` that says which one it is and why. `new EngineSettings().ToText()` gives you a text with every setting to start from, and [the file of the demo](https://github.com/mircin/lafebe/blob/main/samples/Lafebe.Demo/wwwroot/settings.txt) explains each of them. Your game reads the file; the engine does not touch the disk.

Now Greta sees the truth.

```csharp
world.ShowProof("greta", "wolves_took_horse");

Speech speech = world.WhatWouldSay("greta", "finn_sold_horse");
log.Add($"Greta: {speech.Kind}, {speech.ClaimId}, {speech.Motive}");
```

```text
Greta: Lie, finn_sold_horse, SavePride
```

Greta knows better now, but already told Mara, and is proud and dishonest. So Greta would lie.

## 7. Give a character to a language model

Give names to the people and sentences to the claims, then ask for the text.

```csharp
world.SetPersonText("tom", "Tom", "You run the tavern.");
world.SetPersonText("greta", "Greta", "You trade horses, and Finn once ruined a sale of yours.");
world.SetPersonText("mara", "Mara", "You keep the stables. Finn is your nephew.");
world.SetPersonText("finn", "Finn", "You work in the stables.");
world.SetPersonText("player", "the traveller");
world.SetClaimText("finn_sold_horse", "Finn secretly sold the missing horse.");
world.SetClaimText("wolves_took_horse", "Wolves took the missing horse.");

string text = world.DescribeCharacter("greta");
log.Add(text);
```

```text
You are Greta. You trade horses, and Finn once ruined a sale of yours.
You are proud and dishonest.

People:
- Tom: You love them. You trust them.
- Mara: You are not sure how far to trust them.
- Finn: You hate them. You do not trust them at all.

What you know:
- "Finn secretly sold the missing horse."
  You heard this from Tom. You do not believe it. If this comes up, you lie because you have told others and are too proud to take it back. You say: "Finn secretly sold the missing horse."
- "Wolves took the missing horse."
  Nobody has talked to you about this. You saw proof of this with your own eyes. You believe it. If this comes up, you avoid the subject.

You know only what is written here. If you are asked about anything else, say that you have not heard about it.
```

Use this text as the instructions (the system prompt) of the model that plays Greta, and send the words of the player as the message. Three things to keep in mind:

- Ask for a new text before every conversation, because it changes with what happens.
- Do not add world knowledge to the instructions that this character does not have. What is not in the text cannot slip out.
- The engine does not read the conversation. If the player tells Greta something that matters, call `Tell`.

The description in `SetPersonText` appears only in the character's own text, so it may contain secrets. To change the fixed sentences or their language, pass your own `CharacterPhrases` to `DescribeCharacter`.

This text tells the model about secrets and lies, and a clever player can get them out of it. If the player can write anything, use `DescribeOpenly` instead (since 0.1.3). It contains only what the character would say openly, the same as the answers of `WhatWouldSay`: what they are silent about is missing, and a lie is not marked as one. The text can still change when the character learns a secret, if other claims contradict that secret, or if it makes them think worse of somebody: the character may then speak differently about other claims. It takes a description without secrets, because it does not use the one from `SetPersonText`.

## Saving

`Save` gives you the whole world as one text, and `Load` makes a new world from it. The engine does not touch the disk: put the text into the save file of your game.

```csharp
string saved = world.Save();

// Later, with the text from the save file:
KnowledgeWorld loaded = KnowledgeWorld.Load(saved);
speech = loaded.WhatWouldSay("greta", "finn_sold_horse");
log.Add($"Greta after loading: {speech.Kind}, {speech.ClaimId}, {speech.Motive}");
```

```text
Greta after loading: Lie, finn_sold_horse, SavePride
```

The loaded world goes on exactly as the old one would have. You can save at any moment, also in the middle of a day.

- Save the number of the current day yourself. The engine does not give it back, and `AdvanceDay` refuses a day that has already passed.
- The `EngineSettings` are part of the save. If you change them in a new version of your game, old saves keep the old numbers. A loaded world has its own copy, so changing the object you passed to the first world does nothing to it.
- Saves of 0.1.2 and 0.1.3 can be loaded. In such a world people never tire of a rumor, as when the game was begun.
- **The text contains every secret, in plain words.** Players who open the save file can read who the thief is. If that matters, encrypt the file.
- If the text is damaged, incomplete or from a newer version of the engine, `Load` throws a `FormatException` that names the line. A number that was changed to another valid number is not noticed.

## Let an AI score your characters

If your characters exist only as descriptions, let an AI assistant turn them into numbers while you make the game:

1. Copy all of [score-characters-prompt.md](score-characters-prompt.md) into your assistant.
2. Replace the last line with your descriptions, one paragraph for each character.
3. Read the reason next to every number, and change what you see differently. Small models misread idioms, above all in other languages than English: write such things in plain words, or use a larger model.
4. Paste the code after the line that creates the world.

The code adds the people and what they feel about each other. You still decide who talks to whom with `AddRelationship`, because descriptions rarely say it. The result is ordinary code in your game; nothing calls the AI while somebody plays.
