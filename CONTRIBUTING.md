# Contributing to Fedia Morge

Thanks for helping! Bug reports, translations and pull requests are all welcome.

## Ground rules

Fedia Morge deliberately has **no third-party dependencies**, with one exception: `FediaMorge.Desktop`, the app for macOS
and Linux, draws its window with [Avalonia](https://avaloniaui.net) (MIT). Please keep it that way:

- Only the .NET 11 base class library, the Windows SDK projection, native Windows APIs (WIC, Media Foundation,
  Shell, Registry) and the **Windows App SDK** may be used.
- No NuGet packages besides the Windows App SDK components already referenced by `FediaMorge.App`, and the Avalonia
  packages already referenced by `FediaMorge.Desktop`. The libraries and the Windows app must not use Avalonia.

## Code style

The codebase follows Microsoft's C# conventions plus a few strict house rules:

| Rule | Detail |
| --- | --- |
| One type per file | Every class, record, struct, interface and enum lives in its own `.cs` file. |
| Small files | No file longer than ~300 lines; split large classes into helpers or `partial` files. |
| Small methods | No method longer than ~50 lines. |
| Projects | One library per feature (`src/FediaMorge.<Feature>`), depending only on `FediaMorge.Common` and the features it really uses; no cycles. |
| Folders | `Enums/`, `Models/`, `Interfaces/`, `Services/`, `Helpers/`, `ViewModels/`, `Views/`; in the app, one subfolder per feature inside them. |
| Naming | Fully descriptive names — no single letters (`i`, `x`, `r`) or abbreviations (`buf`, `fmt`, `ext`). PascalCase for public members and constants, `_camelCase` for private fields. |
| No magic numbers | Use named constants; explain bit-level logic with a short comment. |
| Contracts | Public services are consumed through interfaces in `Interfaces/`. |
| Docs | XML `/// <summary>` comments on public types and members. |
| Async | `async`/`await` for all I/O. |

## Building and testing

```powershell
dotnet build FediaMorge.slnx
dotnet run --project tests/FediaMorge.SelfTest
```

The self-test runner has no dependencies either. To include the translation tests, point it at an OPUS-MT model:

```powershell
$env:FEDIAMORGE_TEST_MODEL = "C:\path\to\opus-mt-en-de"
dotnet run -c Release --project tests/FediaMorge.SelfTest
```

`Common`, `Compression`, `Archives`, `Audio`, `FFmpeg`, `Subtitles`, `Translation`, `Music`, `Skins`, `Presentation` and
`Desktop` must also run without Windows: they target plain .NET, and CI tests them on macOS and Linux too. `Imaging` and
`Media` are built twice: a shared part, and one with the files that call Windows. Put Windows code there, in `Shell` or
in the app, behind an interface, and its tests in `tests/FediaMorge.SelfTest/WindowsOnly/`.

`FediaMorge.FFmpeg` starts the `ffmpeg` program the user has installed. Do not link its libraries, bundle it or download
it: Fedia Morge stays free of its license that way. Its tests are skipped where ffmpeg is missing.

To run only the shared tests on Windows, add
`-p:SharedOnly=true`.

`FediaMorge.Desktop` starts on Windows as well, which is handy for development:
`dotnet run --project src/FediaMorge.Desktop`.

## Adding a music genre

The generator's genres are plain data: each style is a `MusicStyle` in
`src/FediaMorge.Music/Helpers/Generation/Styles/`, with its drum beats, bass lines, chords, hooks and riffs written as
short strings. [How the music generator works](docs/MUSIC-GENERATOR.md) explains the whole engine, the notation, and
[how to add a genre](docs/MUSIC-GENERATOR.md#add-a-genre) step by step. The self-tests check that every string parses,
that every genre renders cleanly, and that the genre table in that document matches the program, so update the
document together with the code.

## Translating the UI

UI strings live in `src/FediaMorge.Common/Localization/`:

- `Strings.resx` — English, the default and fallback.
- `Strings.<culture>.resx` — one file per language (e.g. `Strings.de.resx`, `Strings.zh-Hans.resx`).

Every language is complete, but the translations are machine-made, so corrections from native speakers are very welcome:
edit the `<value>` in the language's file. Placeholders such as `{0}` must be kept. No code changes are needed.

A new string must be added to `Strings.resx` and to every language file; the self-tests fail when a language misses a
string or its placeholders differ from English.

## License of contributions

Fedia Morge is licensed under the [MIT License](LICENSE).
By submitting a pull request you agree that your contribution is licensed the same way. New source files start with
the same header as the existing ones:

```csharp
// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT
```

You may add your own copyright line below the existing one in files you change substantially; do not remove the
original author's line.
