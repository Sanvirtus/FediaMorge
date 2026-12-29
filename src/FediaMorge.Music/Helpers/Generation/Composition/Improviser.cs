// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Models.Generation;

namespace FediaMorge.Music.Helpers.Generation.Composition;

/// <summary>
///     Solos the way players do: from a vocabulary of licks. Each phrase takes one of the genre's written licks,
///     starts it near where the last one ended, fits it to the chords passing underneath, sometimes repeats it a step
///     away, and climbs through the section toward its high point.
/// </summary>
public sealed class Improviser
{
    private const double RepeatChance = 0.3;
    private const float StartHeight = 0.3f;
    private const float PeakHeight = 0.8f;
    private const float PeakPosition = 0.75f; // of the section
    private const float BaseDynamics = 0.85f;
    private const float PeakDynamics = 0.2f;
    private static readonly int[] StartSteps = [0, 0, 2, -2];
    private static readonly int[] RepeatSteps = [-1, 1, 2];

    private readonly PhraseFitter _fitter;
    private readonly List<Hook> _licks;
    private readonly PhrasePerformer _performer;
    private readonly SongComposer _song;
    private Hook? _last;
    private int _nextStart;
    private List<PhraseNote> _pending = [];

    /// <summary>Reads the licks of the song's style; a style without licks solos on its hooks.</summary>
    public Improviser(SongComposer song)
    {
        _song = song;
        _fitter = new PhraseFitter(song);
        _performer = new PhrasePerformer(song);
        var settings = song.Style.Melody;
        var vocabulary = settings.Licks.Length > 0 ? settings.Licks : settings.Hooks;
        _licks = [.. vocabulary.Select(text => HookParser.Parse(text, song.BarTicks))];
    }

    /// <summary>The solo of one bar, with ticks counted from the bar line.</summary>
    public IReadOnlyList<PhraseNote> PlayBar(BarContext context)
    {
        if (context.BarInSection == 0)
        {
            _pending.Clear();
            _nextStart = 0;
            _last = null;
        }

        var barStart = context.SectionTick;
        var barEnd = barStart + context.BarTicks;
        if (_nextStart < barEnd) StartPhrase(context);
        var due = _pending.Where(note => note.Tick < barEnd)
            .Select(note => note with { Tick = note.Tick - barStart }).ToList();
        _pending = _pending.Where(note => note.Tick >= barEnd).ToList();
        return due;
    }

    private void StartPhrase(BarContext context)
    {
        var random = _song.Random;
        var isRepeat = _last is not null && random.NextDouble() < RepeatChance;
        var lick = isRepeat ? _last! : _licks[random.Next(_licks.Count)];
        var steps = isRepeat ? RepeatSteps : StartSteps;
        var shift = steps[random.Next(steps.Length)];
        var progress = context.BarInSection / (float)context.Section.Plan.Bars;
        var climb = progress < PeakPosition ? progress / PeakPosition : (1f - progress) / (1f - PeakPosition);
        var settings = _song.Style.Melody;
        var height = StartHeight + (PeakHeight - StartHeight) * climb;
        var centre = _song.TonicPitch + settings.RangeLow + (settings.RangeHigh - settings.RangeLow) * height;
        var anchor = _fitter.AnchorFor(lick.Notes, shift, centre);
        var dynamics = BaseDynamics + PeakDynamics * climb;
        var phrase = new List<PhraseNote>();
        foreach (var note in lick.Notes)
        {
            var span = context.Progression.At(_nextStart + note.Tick);
            _performer.Add(phrase, note, _nextStart, _fitter.Fit(note, shift, anchor, span), span);
        }

        _pending.AddRange(phrase.Select(note => note with { Velocity = note.Velocity * dynamics }));
        _nextStart += lick.Bars * _song.BarTicks;
        _last = isRepeat ? null : lick;
    }
}
