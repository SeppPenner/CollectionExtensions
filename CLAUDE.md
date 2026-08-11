# Project rules for Claude

## What this is

CollectionExtensions is a small class library with extension methods for `List<T>`,
`Dictionary<TKey, TValue>` and `ObservableCollection<T>`. Every method is a static extension in the
namespace `CollectionExtensions`, there is no state, no service, no interface and no dependency
beyond the base class library. The repository is **not** published as a NuGet package: no
`GeneratePackageOnBuild`, no push script, no installer. Consumers reference the built assembly or
copy the classes.

One solution `src/CollectionExtensions.sln` with exactly three projects:

- `src/CollectionExtensions/CollectionExtensions.csproj`, `OutputType` `Library`, the actual code.
- `src/ExampleUsage/ExampleUsage.csproj`, `OutputType` `WinExe`, a demo that calls every public
  method once and prints the result.
- `src/CollectionExtensions.Tests/CollectionExtensions.Tests.csproj`, MSTest, added in version
  1.0.8.0.

Layout inside `src/CollectionExtensions`:

- `ListExtension.cs`: `Clone`, `AddIfNotExists`, `UpdateValue`, `DeleteIfExists`, `AreValuesNull`
  plus the private guards `CheckListAndValueIsNull`, `CheckValueIsNull` and `CheckListIsNull`.
- `DictionaryExtension.cs`: `Clone`, `AddIfNotExists`, `Update` (twice, once for key and value and
  once for a `KeyValuePair<TKey, TValue>`), `DeleteIfExistsKey`, `DeleteIfExistsValue`,
  `AreValuesNull`, `AreKeysNull` plus the private helpers.
- `ObservableCollectionExtension.cs`: the same set as the list, without `AreKeysNull`.
- `GlobalUsings.cs`: all usings of the project.

Every public method starts with its null guard and then does one thing. Keep new methods in that
shape and put the guard in a private method next to the existing ones instead of inlining it.

`src/ExampleUsage` holds only `Program.cs`, its own `GlobalUsings.cs` and `Example.ico`.

Layout inside `src/CollectionExtensions.Tests`, one test class per extension class:

- `DictionaryExtensionTests.cs`, `ListExtensionTests.cs`, `ObservableCollectionExtensionTests.cs`.
- `GlobalUsings.cs`: all usings of the test project.

The tests build their data inline, there is no shared fixture and no file on disk. Three of them
pin down the bugs fixed in 1.0.8.0 and name the old exception in their doc comment, so do not
weaken them: `DeleteIfExistsValueRemovesEveryEntryCarryingTheValue`,
`DeleteIfExistsValueRemovesTheEntryCarryingANullValue` and the two
`UpdateValueWithAnUnknownValue...` tests.

Repository root: `README.md` (the only user documentation, with the usage sample), `Changelog.md`,
`License.txt` (MIT), `.gitattributes` and `.gitignore`. The `.editorconfig` sits one level down in
`src`. There is no `Updating.md`, no `HowToUse.md` and no screenshots.

## Build

```powershell
dotnet build src/CollectionExtensions.sln -c Release
```

```powershell
dotnet test src/CollectionExtensions.sln -c Release
```

- Single target framework `net10.0` in all three projects, no multi-targeting.
- All build properties live directly in the three `.csproj` files and are duplicated there. There is
  **no** `Directory.Build.props` in this repository.
- `TreatWarningsAsErrors` is enabled in all three projects, so every warning breaks the build, NuGet
  warnings (`NU****`) from restore included. A clean build reports zero warnings, keep it that way.
- `NU1803` (HTTP source usage during restore) is the one warning suppressed via `NoWarn`. Fix
  warnings instead of extending that list. `NuGetAudit` and `NuGetAuditMode=all` are on, so a
  vulnerable transitive package fails the build too.
- Versions come from GitVersion.MsBuild out of the git tags, for example `1.0.8-1` for the first
  commit after tag `1.0.7`. Never edit a version property or an assembly version by hand.
- Restore needs nuget.org. If a private feed is configured globally on the machine and answers 404
  for public packages, restore fails with `NU1301`. Then build with an explicit source:
  `dotnet build src/CollectionExtensions.sln --source https://api.nuget.org/v3/index.json`.
- Tests are MSTest, in the single test project `src/CollectionExtensions.Tests`, which follows the
  same package set as the sibling repositories: `Microsoft.NET.Test.Sdk`, `MSTest.TestAdapter`,
  `MSTest.TestFramework`, `coverlet.collector` and `GitVersion.MsBuild`. `dotnet test` runs 35
  tests, they need no network, no fixture and touch no file, so a test run leaves the working tree
  untouched. Never claim a test run happened without running it.
- Beyond the tests, a behaviour change is verified by running `ExampleUsage` from a console and
  reading its output.

## Code conventions

Follow the surrounding code, it is consistent throughout every file:

- File header comment block with `<copyright file="..." company="Hämmer Electronics">` and a
  `<summary>`, then the file-scoped namespace.
- XML doc comments on every type and every member, private members included, no exceptions. Each
  generic parameter gets its own `<typeparam>`, each parameter its own `<param>`.
- `Nullable`, `ImplicitUsings` and `LangVersion latest` are enabled.
- New `using` directives go into the `GlobalUsings.cs` of the respective project, inside the
  existing `#pragma warning disable IDE0065` block, never at the top of a file. The editorconfig
  requires usings inside the namespace (`csharp_using_directive_placement=inside_namespace:warning`),
  which global usings cannot satisfy, that is what the pragma is for. Do not add other pragmas. The
  comment text in that block is German because Visual Studio generated it, leave it alone.
- Fields, properties, methods and events are always accessed with `this.` qualification
  (`dotnet_style_qualification_for_*` at severity `warning`). The library itself has no instance
  members, so the rule only matters in new code.
- `src/.editorconfig` also enforces braces everywhere, no multiple blank lines, four spaces, CRLF,
  UTF-8, file scoped namespaces, `System` usings sorted first and `IDE0005` as warning. Analyzer
  warnings are fixed, not silenced.

## Known quirks

Do not silently "clean up" these, they are existing behaviour:

- **`AreValuesNull` and `AreKeysNull` return `true` for an empty collection.** All three are
  implemented with `All`, which is vacuously true on an empty sequence. The names promise a
  statement about the values, the implementation gives "no value contradicts it".
- **`AreKeysNull` can never be `true` for a non empty dictionary.** `TKey` is constrained to
  `notnull`, so `x.Key is null` never holds. The method is effectively a "the dictionary is empty"
  check. It is public API and stays.
- **The README sample and `Program.cs` have drifted apart.** The sample in the README is the older
  version of the demo with its own print helpers and top level usings, `Program.cs` uses file scoped
  namespaces and one shared `PrintIEnumerableToConsole`. Both call the same library methods, which
  is what the sample is there to show. Do not paste `Program.cs` over the sample.
- **`ListExtension` mixes `List<T>` and `IList<T>`.** `Clone` and `AddIfNotExists` take `List<T>`,
  `UpdateValue`, `DeleteIfExists` and `AreValuesNull` take `IList<T>`. Widening the first two would
  change the public API, so the asymmetry stays.
- **Not every `Clone` guards against `null`.** `ListExtension.Clone` calls `CheckListIsNull`,
  `DictionaryExtension.Clone` and `ObservableCollectionExtension.Clone` do not and throw a plain
  `NullReferenceException` instead. With `Nullable` enabled the parameters are non nullable anyway,
  the guards only matter for callers that ignore the annotations.
- **The demo is a `WinExe` that writes to the console.** `ExampleUsage` uses `Console.WriteLine` and
  ends on `Console.ReadKey()`, but its subsystem is Windows, not console. Started from a console it
  inherits that console and works. Started from Explorer it has none, the output goes nowhere and
  `Console.ReadKey` throws an `InvalidOperationException`. Run it from a console.
- **`License.txt` exists three times.** Once at the repository root and once in each project folder.
  None of the three is referenced by a `.csproj`, they are plain tracked files. Leave them alone.
- **`RuntimeIdentifiers win-x64` in the library.** The library project carries a runtime identifier
  although nothing in the code is Windows specific and no runtime specific asset is produced. It is
  inherited from the days of the .NET Framework build, it does not hurt, and removing it would
  change the restore graph of every consumer.
- **AppVeyor badge without CI in the repository.** `README.md` links an AppVeyor build that is
  configured outside of this repository. There is no `.github` folder and no pipeline file here.
- **`src/CollectionExtensions.sln.DotSettings`** is tracked and holds nothing but a ReSharper user
  dictionary (`defg`, `H_00E4mmer`). Leave it alone.
- **`.gitattributes` sets `* text=auto`**, every rule of the Visual Studio template below it is
  commented out. Any binary file added later needs its own rule so that git does not normalize its
  line endings by heuristic.

## Releasing

1. Make the change.
2. Add an entry at the top of `Changelog.md` in the existing format:
   `* **Version 1.0.8.0 (2026-08-11)** : Short description.`
3. Commit that.
4. Tag the commit with the plain version number, no `v` prefix (`1.0.8`, `1.0.7`, ...). The existing
   tags are lightweight tags, create new ones the same way.
5. Push the commits and the tag.

The version in the `Changelog.md` has four parts (`1.0.8.0`), the tag has three (`1.0.8`).
GitVersion turns the tag into the assembly version, so an untagged commit produces something like
`1.0.8-1+Branch.master.Sha...`. There is no installer to build and no package to push, so the
release ends with the push.

## Git

- **Never amend a commit.** No `git commit --amend`, not for a typo in the message, not to add a
  forgotten file, not even when the commit is still local. Write a follow-up commit instead. The
  release versions come from tags on exact commits, an amended commit leaves its tag pointing at a
  commit that no longer exists in the branch.

## Writing style

- Commit messages are written **in English only**: short, precise subject line, explanatory body
  when needed.
- Code comments and comments in project files such as `.csproj` are **always English**, regardless
  of the language used in the conversation.
- **No em dashes or en dashes** (`—`, `–`), neither in prose, commit messages, code comments nor
  documentation. Use a regular hyphen, comma, colon, parentheses or a separate sentence.
- German texts (documentation, chat replies) always use real umlauts and ß, never ASCII
  transliterations such as `ae`, `oe`, `ue` or `ss`. Identifiers, file names and configuration keys
  stay unchanged where umlauts are technically undesirable.
