// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Helpers.Generation.Styles;
using FediaMorge.Music.Models.Generation;
using static FediaMorge.Music.Enums.GenreCategory;

namespace FediaMorge.Music.Helpers.Generation;

/// <summary>Every genre the generator knows, in gallery order.</summary>
public static class GenreCatalog
{
    /// <summary>All genres.</summary>
    public static IReadOnlyList<MusicGenre> All { get; } =
    [
        new("techno", "Techno", Electronic, 0x7C4DFF, [TechnoStyles.Techno, TechnoStyles.DubTechno]),
        new("house", "House", Electronic, 0xFF6D00, [HouseStyles.House, HouseStyles.DeepHouse]),
        new("trance", "Trance", Electronic, 0x00B8D4, [TranceStyles.Trance]),
        new("psytrance", "Psytrance", Electronic, 0xAEEA00, [TranceStyles.Psytrance]),
        new("hardstyle", "Hardstyle", Electronic, 0xFF3D00, [TechnoStyles.Hardstyle]),
        new("eurodance", "Eurodance", Electronic, 0xFF80AB, [HouseStyles.Eurodance]),
        new("drum-and-bass", "Drum & Bass", Electronic, 0x00C853,
            [BreakbeatStyles.DrumAndBass, BreakbeatStyles.Neurofunk]),
        new("jungle", "Jungle", Electronic, 0x64DD17, [BreakbeatStyles.Jungle]),
        new("dubstep", "Dubstep", Electronic, 0x6200EA, [BreakbeatStyles.Dubstep]),
        new("uk-garage", "UK Garage", Electronic, 0xF50057, [HouseStyles.UkGarage]),
        new("synthwave", "Synthwave", Electronic, 0xFF4081, [RetroStyles.Synthwave]),
        new("electro", "Electro", Electronic, 0x2979FF, [TechnoStyles.Electro]),
        new("chiptune", "Chiptune", Electronic, 0x76FF03, [RetroStyles.Chiptune]),
        new("future-bass", "Future Bass", Electronic, 0x18FFFF, [TranceStyles.FutureBass]),
        new("ambient", "Ambient", Chill, 0x4FC3F7, [ChillStyles.Ambient]),
        new("lofi", "Lo-fi Hip-Hop", Chill, 0xBCAAA4, [ChillStyles.LoFi]),
        new("chillout", "Chillout", Chill, 0xFFB74D, [ChillStyles.Chillout]),
        new("vaporwave", "Vaporwave", Chill, 0xEA80FC, [ChillStyles.Vaporwave]),
        new("meditation", "Meditation", Chill, 0x80CBC4, [ChillMoodStyles.Meditation]),
        new("piano-nocturne", "Piano Nocturne", Chill, 0x9FA8DA,
            [ChillMoodStyles.PianoNocturne, ChillMoodStyles.MinimalPiano]),
        new("trap", "Trap", Urban, 0xD50000, [UrbanStyles.Trap]),
        new("drill", "Drill", Urban, 0x90A4AE, [UrbanStyles.Drill]),
        new("phonk", "Phonk", Urban, 0xAA00FF, [UrbanStyles.Phonk, UrbanStyles.MemphisPhonk]),
        new("boom-bap", "Boom Bap", Urban, 0xFFAB00, [UrbanStyles.BoomBap]),
        new("reggaeton", "Reggaeton", Urban, 0xFF6E40, [IslandStyles.Reggaeton]),
        new("rock", "Rock", Band, 0xE53935, [RockStyles.Rock, RockStyles.BluesRock]),
        new("metal", "Metal", Band, 0x757575, [MetalStyles.Metal, MetalStyles.HeavyMetal, MetalStyles.DoomMetal]),
        new("punk", "Punk", Band, 0xFF1744, [RockStyles.Punk]),
        new("grunge", "Grunge", Band, 0x827717, [RockStyles.Grunge]),
        new("surf-rock", "Surf Rock", Band, 0x00ACC1, [RockStyles.Surf]),
        new("blues", "Blues", Band, 0x1E88E5, [BluesStyles.Blues, BluesStyles.SlowBlues, BluesStyles.Boogie]),
        new("jazz", "Jazz", Band, 0xFFC107, [JazzStyles.Jazz, JazzStyles.JazzBallad]),
        new("big-band", "Big Band", Band, 0xFFD600, [JazzStyles.BigBand]),
        new("reggae", "Reggae", Band, 0x43A047, [IslandStyles.Reggae, IslandStyles.Dub]),
        new("funk", "Funk", Band, 0xFF9100, [GrooveStyles.Funk]),
        new("disco", "Disco", Band, 0xE040FB, [GrooveStyles.Disco]),
        new("soul", "Soul", Band, 0x8D6E63, [GrooveStyles.Soul]),
        new("gospel", "Gospel", Band, 0x9575CD, [GrooveStyles.Gospel]),
        new("ska", "Ska", Band, 0xFDD835, [IslandStyles.Ska]),
        new("classical", "Classical", Acoustic, 0xD7CCC8,
            [AcousticStyles.Classical, AcousticStyles.StringQuartet, AcousticStyles.ClassicalWaltz]),
        new("baroque", "Baroque", Acoustic, 0xC5A253, [AcousticStyles.Baroque]),
        new("ragtime", "Ragtime", Acoustic, 0xBF8A5A, [BluesStyles.Ragtime]),
        new("folk", "Folk", Acoustic, 0x8BC34A, [FolkStyles.Folk]),
        new("celtic", "Celtic", Acoustic, 0x2E9E5B, [FolkStyles.CelticJig, FolkStyles.CelticReel]),
        new("medieval", "Medieval", Acoustic, 0x8D8D5A, [FolkStyles.Medieval]),
        new("country", "Country", Acoustic, 0xD4A373, [CountryStyles.Country]),
        new("bluegrass", "Bluegrass", Acoustic, 0x5B9BD5, [CountryStyles.Bluegrass]),
        new("polka", "Polka", Acoustic, 0xEF5DA8, [FolkStyles.Polka]),
        new("bossa-nova", "Bossa Nova", World, 0x26A69A, [LatinStyles.BossaNova]),
        new("salsa", "Salsa", World, 0xFF5252, [LatinStyles.Salsa]),
        new("tango", "Tango", World, 0xB71C1C, [LatinStyles.Tango]),
        new("flamenco", "Flamenco", World, 0xFF7043, [LatinStyles.Flamenco]),
        new("middle-eastern", "Middle Eastern", World, 0xFFB300, [WorldStyles.MiddleEastern]),
        new("indian", "Indian", World, 0xFF8F00, [WorldStyles.Indian]),
        new("east-asian", "East Asian", World, 0xF48FB1, [WorldStyles.EastAsian]),
        new("balkan", "Balkan", World, 0xC62828, [FestivalStyles.Balkan]),
        new("afrobeat", "Afrobeat", World, 0xFFA000, [FestivalStyles.Afrobeat]),
        new("steel-band", "Steel Band", World, 0x00BFA5, [FestivalStyles.SteelBand]),
        new("heroic", "Heroic", Cinematic, 0xFFD54F, [CinematicStyles.Heroic]),
        new("dark-thriller", "Dark Thriller", Cinematic, 0x546E7A, [CinematicStyles.DarkThriller]),
        new("march", "March", Cinematic, 0x5C6BC0, [CinematicStyles.March])
    ];

    /// <summary>The genre with <paramref name="id" />, or null.</summary>
    public static MusicGenre? Find(string id)
    {
        return All.FirstOrDefault(genre => genre.Id == id);
    }
}
