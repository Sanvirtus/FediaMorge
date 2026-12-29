// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Helpers.Generation.Composition;
using FediaMorge.Music.Helpers.Generation.Synthesis;
using FediaMorge.Music.Models.Generation;

namespace FediaMorge.Music.Helpers.Generation.Mixing;

/// <summary>
///     Renders one composed song: asks the <see cref="SongComposer" /> for each bar shortly before it is due,
///     triggers its notes (to the block), renders every track, applies arrangement automation and the sidechain pump,
///     then runs reverb, delay and the master bus. Pull-based: <see cref="Render" /> produces exactly the frames
///     asked for. This file holds setup and event scheduling; the partial files hold mixing and automation.
/// </summary>
public sealed partial class SongRenderer
{
    private const int DrumPolyphony = 32;
    private const int TexturePolyphony = 3;
    private const float TextureReverb = 0.45f;
    private const int EventCompactionThreshold = 2048;
    private const int InitialEventCapacity = 1024;
    private const int ScratchCapacity = 256;
    private const float SecondsPerMinute = 60f;
    private const float DuckReleaseBeats = 0.22f;
    private readonly List<MixerTrack> _activeTracks = [];
    private readonly long _endSample;
    private readonly List<ScheduledNote> _events = new(InitialEventCapacity);
    private readonly long _fadeOutStart;
    private readonly List<ScheduledNote> _scratch = new(ScratchCapacity);

    private readonly long _startSample;
    private readonly MixerTrack?[] _tracks = new MixerTrack?[Enum.GetValues<TrackRole>().Length];
    private readonly string _wobble;
    private int _eventIndex;
    private int _nextBar;

    /// <summary>
    ///     Composes the song for <paramref name="seed" /> and prepares to render it from <paramref name="startFrame" />.
    ///     Starting later still composes every earlier bar (cheap), so the song is identical whatever the start.
    /// </summary>
    public SongRenderer(MusicStyle style, int seed, long startFrame = 0)
    {
        Song = new SongComposer(style, seed);
        _endSample = Song.SampleAtBar(Song.TotalBars + Song.Ending.Bars);
        _fadeOutStart = Song.SampleAtBar(Song.TotalBars);
        var startBar = 0;
        while (startBar + 1 < Song.TotalBars && Song.SampleAtBar(startBar + 1) <= startFrame) startBar++;
        for (var bar = 0; bar < startBar; bar++) ComposeDiscarded(bar);
        _nextBar = startBar;
        _startSample = Song.SampleAtBar(startBar);
        Position = _startSample;

        CreateTracks(style, seed);
        ConfigureMix(style);
        _reverb = new Reverb(style.ReverbRoom, style.ReverbDamp);
        var beatSeconds = SecondsPerMinute / Song.BeatsPerMinute;
        _delay = new PingPongDelay(style.DelayBeats * beatSeconds, style.DelayFeedback, style.DelayTone);
        _master = new MasterBus(style.LoFi, style.LoFiCutoff, style.MasterTrimDecibels, style.CrushBits);
        _wobble = style.WobblePatterns.Length > 0
            ? style.WobblePatterns[(int)((uint)seed % (uint)style.WobblePatterns.Length)]
            : "";
        _duckRelease = SignalMath.SmoothingCoefficient(beatSeconds * DuckReleaseBeats);
        _fadeIn = startFrame > 0 ? 0f : 1f;
        if (startFrame > Position) Skip(startFrame - Position);
    }

    /// <summary>The composed song: tempo, key, instruments, form.</summary>
    public SongComposer Song { get; }

    /// <summary>Frames of the whole song including the reverb tail.</summary>
    public long TotalFrames => _endSample + (long)(Song.Ending.TailSeconds * MusicEngineConstants.SampleRate);

    /// <summary>Frames rendered from the song start (the playhead).</summary>
    public long Position { get; private set; }

    /// <summary>True once the song and its tail are over.</summary>
    public bool IsFinished => Position >= TotalFrames;

    /// <summary>
    ///     Renders <paramref name="frames" /> stereo frames into the arrays from <paramref name="offset" />
    ///     (overwriting).
    /// </summary>
    public void Render(float[] left, float[] right, int offset, int frames)
    {
        var done = 0;
        while (done < frames)
        {
            var count = Math.Min(MusicEngineConstants.BlockSize, frames - done);
            ScheduleAhead();
            TriggerDue(Position + count);
            RenderBlock(left, right, offset + done, count);
            Position += count;
            done += count;
        }
    }

    private void Skip(long frames)
    {
        var left = new float[MusicEngineConstants.BlockSize];
        var right = new float[MusicEngineConstants.BlockSize];
        while (frames > 0)
        {
            var count = (int)Math.Min(MusicEngineConstants.BlockSize, frames);
            Render(left, right, 0, count);
            frames -= count;
        }

        _fadeIn = 0f;
    }

    private void ComposeDiscarded(int bar)
    {
        _scratch.Clear();
        Song.GenerateBar(bar, _scratch);
    }

    private void CreateTracks(MusicStyle style, int seed)
    {
        var trackSeed = seed;
        AddTrack(TrackRole.Bass, Song.BassPreset, ++trackSeed);
        AddTrack(TrackRole.Chords, Song.ChordsPreset, ++trackSeed);
        AddTrack(TrackRole.Pad, Song.PadPreset, ++trackSeed);
        AddTrack(TrackRole.Lead, Song.LeadPreset, ++trackSeed);
        AddTrack(TrackRole.Arpeggio, Song.ArpeggioPreset, ++trackSeed);
        if (style.Kit is { } kit)
        {
            AddTrack(TrackRole.Drums, new InstrumentPreset
            {
                Name = "Drums",
                Create = voiceSeed => new DrumVoice(kit, voiceSeed),
                Polyphony = DrumPolyphony,
                Reverb = style.DrumReverb,
                Delay = style.DrumDelay
            }, ++trackSeed);
        }

        if (!Song.Sections.Any(section => section.Plan.Layers.HasFlag(ArrangementLayers.Texture))) return;
        AddTrack(TrackRole.Texture, new InstrumentPreset
        {
            Name = "Texture",
            Create = voiceSeed => new DrumVoice(new DrumKit(), voiceSeed),
            Polyphony = TexturePolyphony,
            Reverb = TextureReverb
        }, ++trackSeed);
    }

    private void AddTrack(TrackRole role, InstrumentPreset? preset, int seed)
    {
        if (preset is null) return;
        var track = new MixerTrack(role, preset, seed);
        _tracks[(int)role] = track;
        _activeTracks.Add(track);
    }

    /// <summary>Composes bars up to one bar ahead of the playhead.</summary>
    private void ScheduleAhead()
    {
        var horizon = Position + (long)(Song.BarTicks * Song.SamplesPerTick);
        while (_nextBar < Song.TotalBars + Song.Ending.Bars && Song.SampleAtBar(_nextBar) <= horizon)
        {
            _scratch.Clear();
            Song.GenerateBar(_nextBar, _scratch);
            _scratch.Sort((first, second) => first.Start.CompareTo(second.Start));
            _events.AddRange(_scratch);
            _nextBar++;
        }
    }

    private void TriggerDue(long blockEnd)
    {
        while (_eventIndex < _events.Count && _events[_eventIndex].Start < blockEnd)
        {
            var note = _events[_eventIndex++];
            if (note.Start < _startSample) continue;
            if (note.Drum == DrumPiece.Kick) _duck = 1f;
            _tracks[(int)note.Track]?.Trigger(note);
        }

        if (_eventIndex <= EventCompactionThreshold) return;
        _events.RemoveRange(0, _eventIndex);
        _eventIndex = 0;
    }
}
