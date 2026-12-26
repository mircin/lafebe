# Install Lafebe and see it work

Pick the engine you use. Each part ends with a small scene in which a piece of news travels from Anna to Cora to Ben, so you can see that everything is in place. Afterwards, the [integration guide](integration.md) shows how to connect your own characters.

- [Unity](#unity)
- [Godot](#godot)
- [Any other .NET project](#any-other-net-project)

## Unity

You need Unity 2021.2 or newer, and [git](https://git-scm.com) on your computer. If you have just installed git, restart Unity and the Unity Hub.

1. Open *Window > Package Manager* (in Unity 6: *Window > Package Management > Package Manager*).
2. Click *+* and choose *Install package from git URL* (in older versions *Add package from git URL*).
3. Paste this and confirm:

   ```
   https://github.com/mircin/lafebe.git?path=/src/Lafebe
   ```

4. Create a C# script named `Village` in your `Assets` folder and replace its content:

   ```csharp
   using Lafebe;
   using UnityEngine;

   public class Village : MonoBehaviour
   {
       private void Start()
       {
           var world = new KnowledgeWorld(seed: 1);

           world.AddPerson("anna");
           world.AddPerson("cora", Traits.From(TraitPreset.Gossip));
           world.AddPerson("ben");
           world.SetPersonText("anna", "Anna", "You run the inn.");
           world.SetPersonText("cora", "Cora", "You bake bread.");
           world.SetPersonText("ben", "Ben", "You guard the town gate.");
           world.AddRelationship("anna", "cora");
           world.AddRelationship("cora", "ben");

           world.AddClaim("inn_for_sale", topicId: "inn");
           world.SetClaimText("inn_for_sale", "Anna wants to sell the inn.");
           world.Tell("anna", "cora", "inn_for_sale", day: 1);

           Debug.Log("Before: " + world.DescribeCharacter("ben"));

           for (int day = 2; day <= 5; day++)
               foreach (Telling telling in world.AdvanceDay(day))
                   Debug.Log($"Day {day}: {telling.SpeakerId} told {telling.ListenerId}");

           Debug.Log("After: " + world.DescribeCharacter("ben"));
       }
   }
   ```

5. Create an empty object in your scene, drag the script onto it and press Play.

The Console shows who told whom. Click the entries that start with *Before* and *After*: the inn appears in Ben's text only after Cora told him.

**If Unity does not find `Lafebe`:** your script is probably in a folder with its own Assembly Definition. Select that file and add `Lafebe` under *Assembly Definition References*.

**To update,** press *Update* in the Package Manager, or install the same address again. To stay on one version, add `#` and the id of a commit to the address.

## Godot

You need the **.NET version** of Godot 4 and the [.NET SDK](https://dotnet.microsoft.com/download). The standard version of Godot cannot run C#.

1. If your project has no C# script yet, create one, so that Godot makes the `.csproj` file.
2. Open a terminal in the folder of your game and run:

   ```sh
   dotnet add package Lafebe
   ```

3. Create a C# script named `Village.cs` and replace its content:

   ```csharp
   using Godot;
   using Lafebe;

   public partial class Village : Node
   {
       public override void _Ready()
       {
           var world = new KnowledgeWorld(seed: 1);

           world.AddPerson("anna");
           world.AddPerson("cora", Traits.From(TraitPreset.Gossip));
           world.AddPerson("ben");
           world.SetPersonText("anna", "Anna", "You run the inn.");
           world.SetPersonText("cora", "Cora", "You bake bread.");
           world.SetPersonText("ben", "Ben", "You guard the town gate.");
           world.AddRelationship("anna", "cora");
           world.AddRelationship("cora", "ben");

           world.AddClaim("inn_for_sale", topicId: "inn");
           world.SetClaimText("inn_for_sale", "Anna wants to sell the inn.");
           world.Tell("anna", "cora", "inn_for_sale", day: 1);

           GD.Print("Before: " + world.DescribeCharacter("ben"));

           for (int day = 2; day <= 5; day++)
               foreach (Telling telling in world.AdvanceDay(day))
                   GD.Print($"Day {day}: {telling.SpeakerId} told {telling.ListenerId}");

           GD.Print("After: " + world.DescribeCharacter("ben"));
       }
   }
   ```

4. Add a *Node* to your scene, attach the script and run the scene. The result is in the *Output* panel.

## Any other .NET project

```sh
dotnet add package Lafebe
```

Every project that can use .NET Standard 2.1 works: .NET Core 3.0 and newer, including .NET 5 to 10. The old .NET Framework does not.

To use the source instead of the package, clone it next to the folder of your game, not into it:

```sh
git clone https://github.com/mircin/lafebe ../lafebe
dotnet add YourGame.csproj reference ../lafebe/src/Lafebe/Lafebe.csproj
```

## Where was it tried?

| Where | Result |
|---|---|
| Unity 6000.6, editor | works |
| Unity 6000.6, Windows build (Mono) | works |
| Unity 6000.6, web build (IL2CPP) | works |
| Godot 4.8 .NET, Windows | works |
| Phones, consoles, macOS, Linux, older versions of Unity and Godot | not tried |

If you try one of these, please [open an issue](https://github.com/mircin/lafebe/issues) and say how it went.

## Next steps

- [Integration guide](integration.md): your characters, their relationships, saving, and the text for your language model.
- [Prompt for scoring characters](score-characters-prompt.md): turn written character descriptions into code.
