// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Helpers.Generation;

/// <summary>
///     Invents a song title from word lists that suit the genre's shelf; the same seed gives the same title.
/// </summary>
public static class SongTitleGenerator
{
    private const int TitleSalt = 0x5EED;
    private const double TwoWordChance = 0.55;
    private const double OfChance = 0.5;

    private static readonly string[] SharedAdjectives =
    [
        "Silver", "Golden", "Midnight", "Endless", "Hidden", "Electric", "Velvet", "Distant", "Burning", "Crystal",
        "Neon", "Quiet", "Wild", "Lost", "Broken", "Secret", "Falling", "Rising", "Northern", "Restless"
    ];

    private static readonly string[] SharedNouns =
    [
        "Horizon", "River", "Signal", "Garden", "Mirror", "Echo", "Lantern", "Harbor", "Comet", "Tide",
        "Highway", "Shadow", "Ember", "Orbit", "Window", "Compass", "Storm", "Valley", "Skyline", "Heart"
    ];

    private static readonly Dictionary<GenreCategory, string[]> CategoryAdjectives = new()
    {
        [GenreCategory.Electronic] =
            ["Digital", "Hyper", "Synthetic", "Pulsing", "Chrome", "Infinite", "Laser", "Binary"],
        [GenreCategory.Chill] = ["Soft", "Sleepy", "Hazy", "Warm", "Drifting", "Rainy", "Gentle", "Faded"],
        [GenreCategory.Band] = ["Dusty", "Loud", "Smoky", "Rolling", "Blue", "Groovy", "Raw", "Late-Night"],
        [GenreCategory.Urban] = ["Concrete", "Heavy", "Cold", "Downtown", "Street", "Ice", "Gold-Chain", "Rooftop"],
        [GenreCategory.Acoustic] = ["Old", "Green", "Morning", "Wooden", "Gentle", "Autumn", "Highland", "Candlelit"],
        [GenreCategory.World] = ["Desert", "Sunlit", "Spice", "Moonlit", "Island", "Caravan", "Lotus", "Saffron"],
        [GenreCategory.Cinematic] = ["Last", "Iron", "Ancient", "Fallen", "Eternal", "Victorious", "Dark", "Final"]
    };

    private static readonly Dictionary<GenreCategory, string[]> CategoryNouns = new()
    {
        [GenreCategory.Electronic] =
            ["Circuit", "Pulse", "Frequency", "Machine", "Voltage", "Grid", "Nebula", "Mainframe"],
        [GenreCategory.Chill] = ["Clouds", "Tea", "Rain", "Dreams", "Sunday", "Pillow", "Snowfall", "Daydream"],
        [GenreCategory.Band] = ["Boogie", "Saloon", "Groove", "Jam", "Crossroads", "Jukebox", "Avenue", "Stage"],
        [GenreCategory.Urban] = ["Block", "Hustle", "Corner", "Streets", "Cypher", "Avenue", "Crown", "Hood"],
        [GenreCategory.Acoustic] = ["Meadow", "Fireside", "Sonata", "Ballad", "Orchard", "Waltz", "Tavern", "Hearth"],
        [GenreCategory.World] = ["Bazaar", "Lagoon", "Temple", "Market", "Monsoon", "Oasis", "Carnival", "Dunes"],
        [GenreCategory.Cinematic] = ["Kingdom", "Legion", "Siege", "Citadel", "Oath", "Frontier", "Throne", "Reckoning"]
    };

    /// <summary>A title for a song in <paramref name="category" /> written from <paramref name="seed" />.</summary>
    public static string Create(GenreCategory category, int seed)
    {
        var random = new Random(seed ^ TitleSalt);
        var adjectives = SharedAdjectives.Concat(CategoryAdjectives[category]).ToArray();
        var nouns = SharedNouns.Concat(CategoryNouns[category]).ToArray();
        var adjective = adjectives[random.Next(adjectives.Length)];
        var noun = nouns[random.Next(nouns.Length)];
        if (random.NextDouble() >= TwoWordChance) return $"{adjective} {noun}";
        var second = nouns[random.Next(nouns.Length)];
        if (second == noun) return $"{adjective} {noun}";
        return random.NextDouble() < OfChance ? $"{noun} of the {adjective} {second}" : $"The {noun} {second}";
    }
}
