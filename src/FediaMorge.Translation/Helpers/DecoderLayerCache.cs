// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Translation.Helpers;

/// <summary>
///     Per-layer state of incremental decoding: keys/values of every token generated so far (so each step only
///     processes the new token) and the encoder keys/values for cross-attention (computed once per sentence).
/// </summary>
internal sealed class DecoderLayerCache(
    int maximumSteps,
    int modelDimension,
    float[] crossKeys,
    float[] crossValues,
    int sourceLength)
{
    public float[] SelfKeys { get; } = new float[maximumSteps * modelDimension];

    public float[] SelfValues { get; } = new float[maximumSteps * modelDimension];

    public int StepCount { get; private set; }

    public float[] CrossKeys { get; } = crossKeys;

    public float[] CrossValues { get; } = crossValues;

    public int SourceLength { get; } = sourceLength;

    /// <summary>Appends the key and value of the newest token.</summary>
    public void Append(float[] key, float[] value)
    {
        key.CopyTo(SelfKeys, StepCount * modelDimension);
        value.CopyTo(SelfValues, StepCount * modelDimension);
        StepCount++;
    }
}
