// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Helpers.Generation.Theory;
using FediaMorge.Music.Models.Generation;

namespace FediaMorge.Music.Helpers.Generation.Composition;

/// <summary>
///     Builds a section's melody from the genre's written hooks, the way a songwriter would: state the hook, say it
///     again with another ending or a step higher, answer it with a second idea, close on the tonic. The hook itself
///     is either played as written or crossed with another one (the rhythm of the first, the contour of the second),
///     so songs of a genre share its accent without sharing a tune.
/// </summary>
public sealed class ThemeWriter
{
    private const int TwelveBarForm = 12;
    private const int PeriodBars = 8;
    private const int LongPhraseBars = 4;
    private const double CrossChance = 0.4;
    private const float ClosestNoteCounts = 0.65f; // hooks of very different density make nonsense when crossed
    private const double MoveChance = 0.35;
    private const int TailShare = 4; // a restatement changes the last quarter of the phrase
    private const float ChorusLift = 0.68f;
    private const float VerseLift = 0.42f;
    private static readonly int[] MoveSteps = [-2, 2, 4];
    private static readonly int[] SequenceSteps = [-1, 1, -2, 2];

    private static readonly PhraseRole[][] ShortForms =
    [
        [PhraseRole.Statement, PhraseRole.Restatement, PhraseRole.Contrast, PhraseRole.Cadence],
        [PhraseRole.Statement, PhraseRole.Contrast, PhraseRole.Statement, PhraseRole.Cadence],
        [PhraseRole.Statement, PhraseRole.Sequence, PhraseRole.Contrast, PhraseRole.Cadence],
        [PhraseRole.Statement, PhraseRole.Restatement, PhraseRole.Statement, PhraseRole.Cadence]
    ];

    private static readonly PhraseRole[] CallForm =
        [PhraseRole.Statement, PhraseRole.Rest, PhraseRole.Restatement, PhraseRole.Cadence];

    private static readonly PhraseRole[] BluesForm =
    [
        PhraseRole.Statement, PhraseRole.Rest, PhraseRole.Statement, PhraseRole.Rest, PhraseRole.Contrast,
        PhraseRole.Cadence
    ];

    private readonly PhraseFitter _fitter;
    private readonly List<Hook> _hooks;
    private readonly PhrasePerformer _performer;
    private readonly SongComposer _song;

    /// <summary>Reads the hooks of the song's style.</summary>
    public ThemeWriter(SongComposer song)
    {
        _song = song;
        _fitter = new PhraseFitter(song);
        _performer = new PhrasePerformer(song);
        _hooks = [.. song.Style.Melody.Hooks.Select(text => HookParser.Parse(text, song.BarTicks))];
    }

    /// <summary>Writes the melody of the sections in <paramref name="slot" />.</summary>
    public Theme Compose(Progression progression, SectionSlot slot)
    {
        var main = NewHook(null);
        var contrast = NewHook(main);
        var bars = progression.Bars == TwelveBarForm ? TwelveBarForm : Math.Max(PeriodBars, progression.Bars);
        var settings = _song.Style.Melody;
        var lift = slot == SectionSlot.B ? ChorusLift : VerseLift;
        var centre = _song.TonicPitch + settings.RangeLow + (settings.RangeHigh - settings.RangeLow) * lift;
        var anchor = _fitter.AnchorFor(main.Notes, 0, centre);
        var notes = new List<PhraseNote>();
        var form = FormFor(bars, main.Bars);
        for (var index = 0; index < form.Length; index++)
        {
            var start = index * main.Bars * _song.BarTicks;
            if (start >= bars * _song.BarTicks) break;
            if (form[index] == PhraseRole.Rest) continue;
            var hook = form[index] == PhraseRole.Contrast ? contrast : main;
            WritePhrase(notes, progression, hook, form[index], start, anchor);
        }

        return new Theme(bars, notes);
    }

    private PhraseRole[] FormFor(int bars, int phraseBars)
    {
        if (phraseBars >= LongPhraseBars) return [PhraseRole.Statement, PhraseRole.Cadence, PhraseRole.Cadence];
        if (bars == TwelveBarForm) return BluesForm;
        if (_song.Random.NextDouble() < _song.Style.Melody.CallAndResponse) return CallForm;
        var form = ShortForms[_song.Random.Next(ShortForms.Length)];
        return bars > PeriodBars ? [.. form, .. form] : form;
    }

    /// <summary>A hook of the genre, sometimes crossed with another one or started from another degree.</summary>
    private Hook NewHook(Hook? companion)
    {
        var options = companion is null ? _hooks : _hooks.Where(hook => hook.Bars == companion.Bars).ToList();
        var hook = options[_song.Random.Next(options.Count)];
        var other = options[_song.Random.Next(options.Count)];
        var isCrossed = _song.Random.NextDouble() < CrossChance;
        var isMoved = _song.Random.NextDouble() < MoveChance;
        var move = MoveSteps[_song.Random.Next(MoveSteps.Length)];
        if (isCrossed && FitTogether(hook, other)) hook = Cross(hook, other);
        return isMoved ? hook with { Notes = [.. hook.Notes.Select(note => Moved(note, move))] } : hook;
    }

    private static bool FitTogether(Hook rhythm, Hook contour)
    {
        var fewer = Math.Min(rhythm.Notes.Count, contour.Notes.Count);
        var more = Math.Max(rhythm.Notes.Count, contour.Notes.Count);
        return rhythm.Bars == contour.Bars && fewer >= ClosestNoteCounts * more;
    }

    /// <summary>The rhythm of one hook with the melodic line of another.</summary>
    private static Hook Cross(Hook rhythm, Hook contour)
    {
        var notes = new List<HookNote>();
        for (var index = 0; index < rhythm.Notes.Count; index++)
        {
            var source = contour.Notes[index * contour.Notes.Count / rhythm.Notes.Count];
            notes.Add(rhythm.Notes[index] with { Degree = source.Degree, Alteration = source.Alteration });
        }

        return rhythm with { Notes = notes };
    }

    private static HookNote Moved(HookNote note, int steps)
    {
        return note.Alteration == 0 ? note with { Degree = note.Degree + steps } : note;
    }

    private void WritePhrase(List<PhraseNote> notes, Progression progression, Hook hook, PhraseRole role, int start,
        int anchor)
    {
        var length = hook.Bars * _song.BarTicks;
        var shift = role == PhraseRole.Sequence ? SequenceSteps[_song.Random.Next(SequenceSteps.Length)] : 0;
        var tail = role == PhraseRole.Restatement ? SequenceSteps[_song.Random.Next(SequenceSteps.Length)] : 0;
        var closing = length - _song.BarTicks;
        var tailStart = length - length / TailShare;
        foreach (var note in hook.Notes)
        {
            if (role == PhraseRole.Cadence && note.Tick >= closing) break;
            var span = progression.At(start + note.Tick);
            var pitch = _fitter.Fit(note, note.Tick >= tailStart ? shift + tail : shift, anchor, span);
            _performer.Add(notes, note, start, pitch, span);
        }

        if (role == PhraseRole.Cadence) WriteCadence(notes, progression, start + closing, anchor);
        PhrasePerformer.Shape(notes, start, length);
    }

    /// <summary>The last bar: down to the tonic by step, held so that the phrase lands and breathes.</summary>
    private void WriteCadence(List<PhraseNote> notes, Progression progression, int barStart, int anchor)
    {
        const int beat = MusicEngineConstants.TicksPerBeat;
        var span = progression.At(barStart);
        var previous = notes.Count > 0 ? notes[^1].Pitch : anchor;
        var tonic = Nearest(previous, _song.TonicPitch);
        var isPickup = _song.Random.Next(2) == 0;
        if (isPickup)
        {
            var lead = MusicTheory.Step(tonic, previous >= tonic ? 1 : -1, _song.TonicPitch, span.Scale);
            _performer.Add(notes, new HookNote(0, beat, 0), barStart, lead, span);
        }

        var tick = isPickup ? beat : 0;
        _performer.Add(notes, new HookNote(tick, _song.BarTicks - tick - beat / 2, 0), barStart, tonic, span);
    }

    private static int Nearest(int pitch, int tonic)
    {
        const int octave = MusicEngineConstants.OctaveSemitones;
        return tonic + octave * (int)Math.Round((pitch - tonic) / (double)octave);
    }
}
