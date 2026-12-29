// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Models.Generation;

namespace FediaMorge.Music.Helpers.Generation.Synthesis;

/// <summary>Adds an instrument's fixed <see cref="Formant" /> resonances to its sound, in stereo.</summary>
public sealed class FormantBank
{
    private const float FlatDamping = 1.4142f;
    private const float ResonanceDampingRange = 1.36f; // the filter's own law, undone to keep every peak at its level
    private readonly StateVariableFilter[] _left;
    private readonly float[] _levels;
    private readonly StateVariableFilter[] _right;

    /// <summary>Tunes one pair of filters per formant.</summary>
    public FormantBank(Formant[] formants)
    {
        _left = new StateVariableFilter[formants.Length];
        _right = new StateVariableFilter[formants.Length];
        _levels = new float[formants.Length];
        for (var index = 0; index < formants.Length; index++)
        {
            var (frequency, level, resonance) = formants[index];
            _left[index].Set(frequency, resonance);
            _right[index].Set(frequency, resonance);
            _levels[index] = level * (FlatDamping - ResonanceDampingRange * resonance);
        }
    }

    /// <summary>Silences the resonances before a new note.</summary>
    public void Reset()
    {
        for (var index = 0; index < _left.Length; index++)
        {
            _left[index].Reset();
            _right[index].Reset();
        }
    }

    /// <summary>Adds the resonances to one stereo sample.</summary>
    public void Process(ref float left, ref float right)
    {
        var dryLeft = left;
        var dryRight = right;
        for (var index = 0; index < _left.Length; index++)
        {
            left += _left[index].Bandpass(dryLeft) * _levels[index];
            right += _right[index].Bandpass(dryRight) * _levels[index];
        }
    }
}
