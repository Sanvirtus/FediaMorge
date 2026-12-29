// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Models.Generation;

/// <summary>
///     A drum pattern used from <paramref name="MinimumEnergy" /> upward. The pattern is one row per drum,
///     <c>Letter:steps</c>, rows separated by <c>|</c>; <c>/</c> starts the next bar of a longer groove. Each row's
///     length sets its own grid (16 = sixteenths, 12 = triplet eighths, 8 = eighths). Steps: <c>X</c> accent,
///     <c>x</c> hit, <c>o</c> ghost, <c>?</c> a ghost that plays on some bars only, <c>.</c> rest. Row letters: K
///     kick, S snare, C clap, R rim, H closed hat, O open hat, Y ride, Z shaker, T tambourine, L low tom, M mid tom,
///     U high tom, P timpani, A taiko, G conga, N low conga, B bongo, W cowbell, V clave, D darbuka, F finger snap.
/// </summary>
/// <param name="MinimumEnergy">Lowest section energy (0–1) that uses this groove.</param>
/// <param name="Pattern">The rows.</param>
public sealed record Groove(float MinimumEnergy, string Pattern);
