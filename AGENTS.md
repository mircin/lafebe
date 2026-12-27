# Lafebe

A C# engine for games with AI characters. It keeps, for each character separately, what they heard, what they believe and what they say. A model is never given what its character does not know.

- Scope, decisions and acceptance criteria: `docs/dev/Notes.md`. Do not assume a product decision nobody made; write it there as a suggestion ("Öneriler") or an open question ("Açık").
- Next work: `docs/dev/Backlog.md`. Finished work moves to `docs/dev/Log.md`.

## Rules
- The core library is written for `netstandard2.1` and C# 9 and uses no external packages (Unity). Tests and demo may use current .NET.
- The same start and the same seed give the same result on every machine. A result must not depend on the clock, `string.GetHashCode()`, the order of a dictionary or the version of `System.Random`.
- The core calls no AI and touches neither network nor disk.
- Code names, the documentation of the public API, `README.md` and `docs/guide` are in English. Commit messages are in English too. Notes in `docs/dev` are in Turkish.
- The code in `README.md` and `docs/guide` is compiled and run by tests (`ReadmeExample.cs`, `GuideExample.cs`, `PromptExample.cs`). Change both together. `docs/guide/install.md` is the exception: its two scripts need Unity and Godot, so try them there by hand after changing them.
- `src/Lafebe` is also a Unity package: no subfolders, and every new file needs a `.meta` file with an id of its own.
- `src/Lafebe` is also a Unity package. A new file there needs a `.meta` file with an id of its own that never changes; a test checks this.
- Tests check behaviour: "when this happens, that must follow". Never loosen a test to make it pass.
- No commit while a test fails. Pushing, publishing and the license need the approval of the project owner.

## Commands
- Build and test: `dotnet test`
- Speed: `dotnet run -c Release --project samples/Lafebe.Benchmark`
- Checks: `dotnet run -c Release --project samples/Lafebe.Checks`. Run it after changing the engine; `README.md` shows its result.
- Leaks: `dotnet run -c Release --project samples/Lafebe.Leaks -- <model>` asks a real model difficult questions; the answers have to be read. `README.md` shows the result.
- Demo: `dotnet run --project samples/Lafebe.Demo`, then `http://localhost:5210`. Restart the server after changing code.
