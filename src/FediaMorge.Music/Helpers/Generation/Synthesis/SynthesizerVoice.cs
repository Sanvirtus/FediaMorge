// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Models.Generation;

namespace FediaMorge.Music.Helpers.Generation.Synthesis;

/// <summary>
///     One sounding note of one instrument. A track owns a fixed pool of these (allocated once per song, never during
///     playback) and reuses them. The base class handles the gate: each note carries its own length, so there are no
///     separate note-off events to schedule.
/// </summary>
public abstract class SynthesizerVoice
{
    private int _gateRemaining;
    private bool _isGateOpen;

    /// <summary>True while the voice produces sound.</summary>
    public bool IsActive { get; protected set; }

    /// <summary>The MIDI pitch of the current note.</summary>
    public float Pitch { get; private set; }

    /// <summary>
    ///     Samples rendered since the last start: the oldest voice is stolen when a track runs out of free voices.
    /// </summary>
    public long Age { get; private set; }

    /// <summary>
    ///     Set by the owning track before every render: global pitch drift in semitones (lo-fi tape wow).
    /// </summary>
    public float PitchOffset { get; set; }

    /// <summary>
    ///     Set by the owning track before every render: multiplier on the filter cutoff (sweeps, acid "tweaking",
    ///     wobble).
    /// </summary>
    public float CutoffScale { get; set; } = 1f;

    /// <summary>
    ///     True during <see cref="OnStart" /> when the voice was still sounding (a mono retrigger or a stolen voice):
    ///     resetting phases or filter state then would click.
    /// </summary>
    protected bool Retriggered { get; private set; }

    /// <summary>Starts a note.</summary>
    public void Start(in ScheduledNote note)
    {
        Retriggered = IsActive;
        Pitch = note.Pitch;
        Age = 0;
        IsActive = true;
        _gateRemaining = Math.Max(1, note.Length);
        _isGateOpen = true;
        OnStart(note);
    }

    /// <summary>
    ///     Mono legato: moves an already-sounding voice to a new pitch without retriggering its envelopes.
    /// </summary>
    public void Legato(in ScheduledNote note)
    {
        Pitch = note.Pitch;
        _gateRemaining = Math.Max(1, note.Length);
        _isGateOpen = true;
        OnLegato(note);
    }

    /// <summary>Ends the note normally.</summary>
    public void Release()
    {
        if (!_isGateOpen) return;
        _isGateOpen = false;
        OnRelease();
    }

    /// <summary>Fast fade-out regardless of the gate: voice stealing and hi-hat choke.</summary>
    public void Kill()
    {
        _isGateOpen = false;
        OnKill();
    }

    /// <summary>Adds this voice's output into the given stereo buffers.</summary>
    public void Render(float[] left, float[] right, int count)
    {
        if (!IsActive) return;
        if (_isGateOpen)
        {
            _gateRemaining -= count;
            if (_gateRemaining <= 0) Release();
        }

        Age += count;
        OnRender(left, right, count);
    }

    /// <summary>Begins the sound of a new note.</summary>
    protected abstract void OnStart(in ScheduledNote note);

    /// <summary>Moves to a new pitch without retriggering; restarts by default.</summary>
    protected virtual void OnLegato(in ScheduledNote note)
    {
        OnStart(note);
    }

    /// <summary>Begins the release.</summary>
    protected abstract void OnRelease();

    /// <summary>Begins a fast fade-out.</summary>
    protected abstract void OnKill();

    /// <summary>Adds <paramref name="count" /> samples of sound into the buffers.</summary>
    protected abstract void OnRender(float[] left, float[] right, int count);
}
