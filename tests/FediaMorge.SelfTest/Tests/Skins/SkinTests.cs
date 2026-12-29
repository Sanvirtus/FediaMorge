// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.IO.Compression;
using FediaMorge.SelfTest.Helpers;
using FediaMorge.Skins.Helpers;
using FediaMorge.Skins.Services;

namespace FediaMorge.SelfTest.Tests.Skins;

/// <summary>Skin format, validation, the built-in skins and installing user skins.</summary>
internal static class SkinTests
{
    private const int MinimumBuiltInSkins = 20;

    private const string MinimalSkin = """
                                       {
                                         // comments and trailing commas are allowed for hand-written skins
                                         "id": "test-skin",
                                         "name": "Test skin",
                                         "colors": { "accent": "#FF8800" },
                                         "shape": { "cornerRadius": 999 },
                                         "effects": [ { "kind": "Particles", "count": 5000, "colors": [ "#FFFFFF", "nope" ] } ],
                                       }
                                       """;

    [SelfTest]
    public static void BuiltInSkinsLoadInGalleryOrder()
    {
        var skins = new SkinService(TestFiles.PathFor("skins-empty")).LoadAll();
        Check.Equal("classic,neon,sakura,forest,cosmos", string.Join(',', skins.Take(5).Select(skin => skin.Id)),
            "built-in order");
        Check.That(skins.Count >= MinimumBuiltInSkins,
            $"at least {MinimumBuiltInSkins} built-in skins (found {skins.Count})");
        Check.That(skins.All(skin => skin.IsBuiltIn), "built-in flag");
        Check.Equal(skins.Count, skins.Select(skin => skin.Id).Distinct().Count(), "unique ids");
        Check.That(skins.All(skin => skin.Effects.Count > 0), "every built-in skin is animated");
        Check.That(skins.All(skin => skin.Effects.All(effect => effect.Colors.Count > 0)),
            "every effect keeps its colors");
        var cosmos = skins.Single(skin => skin.Id == "cosmos");
        Check.Equal(CoverShape.Circle, cosmos.Layout.CoverShape, "cosmos cover");
        Check.Equal(2, cosmos.Effects.Count, "cosmos effects");
        var gothic = skins.Single(skin => skin.Id == "gothic");
        Check.That(gothic.Effects.Any(effect => effect is { Shape: ParticleShape.Bat, Motion: ParticleMotion.Wander }),
            "gothic bats");
    }

    [SelfTest]
    public static void ParsesColorsWithAndWithoutAlpha()
    {
        Check.That(SkinColorParser.TryParse("#00E5FF", out var opaque) && opaque == 0xFF00E5FF,
            "#RRGGBB gets full alpha");
        Check.That(SkinColorParser.TryParse("#8000E5FF", out var translucent) && translucent == 0x8000E5FF,
            "#AARRGGBB");
        Check.That(!SkinColorParser.IsValid("#12345") && !SkinColorParser.IsValid("cyan"), "invalid colors");
    }

    [SelfTest]
    public static void ValidatorClampsNumbersAndDropsBadParticleColors()
    {
        var skin = SkinValidator.Normalize(SkinJson.Parse(MinimalSkin));
        Check.Equal(40.0, skin.Shape.CornerRadius, "corner radius clamped");
        Check.Equal(200, skin.Effects[0].Count, "particle count clamped");
        Check.Equal(1, skin.Effects[0].Colors.Count, "invalid particle color dropped");
        Check.Equal(NavigationPlacement.Top, skin.Layout.Navigation, "missing parts fall back to the classic layout");
    }

    [SelfTest]
    public static void ValidatorRejectsBadIdsAndColors()
    {
        var badColor = SkinJson.Parse("""{ "id": "x", "name": "X", "colors": { "accent": "pink" } }""");
        Check.That(Throws(() => SkinValidator.Normalize(badColor)).Contains("accent"),
            "the message names the bad field");
        var badId = SkinJson.Parse("""{ "id": "My Skin", "name": "X" }""");
        Check.That(Throws(() => SkinValidator.Normalize(badId)).Contains("id"), "ids must be simple");
    }

    [SelfTest]
    public static async Task InstallsFromFolderAndArchiveCopiesAndDeletes()
    {
        var root = TestFiles.PathFor("skins-user");
        if (Directory.Exists(root)) Directory.Delete(root, true);
        var service = new SkinService(root);

        var source = Path.Combine(TestFiles.PathFor("skin-source"), "pack");
        Directory.CreateDirectory(source);
        File.WriteAllText(Path.Combine(source, SkinJson.FileName), MinimalSkin);
        File.WriteAllBytes(Path.Combine(source, "background.png"), [1, 2, 3]);
        var installed = await service.InstallAsync(source);
        Check.That(File.Exists(Path.Combine(root, "test-skin", "background.png")), "assets copied with the skin");

        var archive = TestFiles.PathFor("test-skin.fmskin");
        File.Delete(archive);
        ZipFile.CreateFromDirectory(TestFiles.PathFor("skin-source"), archive); // skin inside a top-level folder
        await service.InstallAsync(archive);
        var builtIn = new SkinService(TestFiles.PathFor("skins-empty")).LoadAll().Count;
        Check.Equal(builtIn + 1, service.LoadAll().Count,
            "the built-in skins plus the installed one (replaced, not duplicated)");

        var copyFolder = await service.CreateCopyAsync(installed, "Test skin");
        Check.Equal("test-skin-2", Path.GetFileName(copyFolder), "copies get a unique id");
        service.Delete("test-skin");
        Check.That(service.LoadAll().All(skin => skin.Id != "test-skin"), "user skin deleted");
        Check.That(Throws(() => service.Delete("classic")).Length > 0, "built-in skins cannot be deleted");
        Check.Equal("classic", service.Find("does-not-exist").Id, "unknown ids fall back to classic");
    }

    private static string Throws(Action action)
    {
        try
        {
            action();
        }
        catch (Exception exception) when (exception is InvalidDataException or InvalidOperationException)
        {
            return exception.Message;
        }

        throw new CheckFailedException("expected an exception");
    }
}
