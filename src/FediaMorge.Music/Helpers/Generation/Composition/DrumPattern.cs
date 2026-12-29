// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Models.Generation;

namespace FediaMorge.Music.Helpers.Generation.Composition;

/// <summary>A parsed drum groove; see <see cref="Groove" /> for the text format.</summary>
public sealed class DrumPattern
{
    private const char RowSeparator = '|';
    private const char LetterSeparator = ':';
    private const int MinimumRowLength = 3;
    private const float AccentVelocity = 1f;
    private const float HitVelocity = 0.72f;
    private const float GhostVelocity = 0.36f;
    private const float MaybeVelocity = 0.32f;
    private const double MaybeChance = 0.5;

    private static readonly Dictionary<char, DrumPiece> Pieces = new()
    {
        ['K'] = DrumPiece.Kick, ['S'] = DrumPiece.Snare, ['C'] = DrumPiece.Clap, ['R'] = DrumPiece.Rim,
        ['H'] = DrumPiece.ClosedHat, ['O'] = DrumPiece.OpenHat, ['Y'] = DrumPiece.Ride, ['Z'] = DrumPiece.Shaker,
        ['T'] = DrumPiece.Tambourine, ['L'] = DrumPiece.TomLow, ['M'] = DrumPiece.TomMid, ['U'] = DrumPiece.TomHigh,
        ['P'] = DrumPiece.Timpani, ['A'] = DrumPiece.Taiko, ['G'] = DrumPiece.Conga, ['N'] = DrumPiece.LowConga,
        ['B'] = DrumPiece.Bongo, ['W'] = DrumPiece.Cowbell, ['V'] = DrumPiece.Clave, ['D'] = DrumPiece.Darbuka,
        ['F'] = DrumPiece.FingerSnap
    };

    /// <summary>Parses <paramref name="text" />.</summary>
    /// <exception cref="FormatException">A row is malformed or names an unknown drum.</exception>
    public DrumPattern(string text)
    {
        foreach (var row in text.Split(RowSeparator,
                     StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
        {
            if (row.Length < MinimumRowLength || row[1] != LetterSeparator ||
                !Pieces.TryGetValue(row[0], out var piece)) throw new FormatException($"Bad drum row '{row}'");

            Rows.Add((piece, row[2..]));
        }
    }

    /// <summary>Each drum with its steps.</summary>
    public List<(DrumPiece Piece, string Steps)> Rows { get; } = [];

    /// <summary>True when the groove plays <paramref name="piece" />.</summary>
    public bool Has(DrumPiece piece)
    {
        return Rows.Exists(row => row.Piece == piece);
    }

    /// <summary>Velocity for a step character, or 0 for silence; '?' rolls its dice per bar.</summary>
    public static float Velocity(char step, Random random)
    {
        return step switch
        {
            'X' => AccentVelocity,
            'x' => HitVelocity,
            'o' => GhostVelocity,
            '?' => random.NextDouble() < MaybeChance ? MaybeVelocity : 0f,
            _ => 0f
        };
    }
}
