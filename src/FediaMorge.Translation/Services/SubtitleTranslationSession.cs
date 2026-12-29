// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Subtitles.Helpers;
using FediaMorge.Translation.Helpers;

namespace FediaMorge.Translation.Services;

/// <summary>
///     Real-time subtitle translation for the player: a background worker translates cues continuously, always
///     choosing the next untranslated cue at or after the current playback position, so what the viewer is about
///     to see is translated first. Seeking simply moves the priority window.
/// </summary>
internal sealed class SubtitleTranslationSession : ISubtitleTranslationSession
{
    private const int NotFound = -1;
    private readonly CancellationTokenSource _stop = new();
    private readonly string?[] _translations;

    private readonly SubtitleCueTranslator _translator;
    private long _positionTicks;
    private int _translatedCount;

    public SubtitleTranslationSession(IReadOnlyList<SubtitleCue> cues, SubtitleCueTranslator translator)
    {
        Cues = cues;
        _translator = translator;
        _translations = new string?[cues.Count];
        _ = Task.Run(RunAsync);
    }

    /// <inheritdoc />
    public IReadOnlyList<SubtitleCue> Cues { get; }

    /// <inheritdoc />
    public int TranslatedCount => Volatile.Read(ref _translatedCount);

    /// <inheritdoc />
    public bool IsCompleted => TranslatedCount == Cues.Count;

    /// <inheritdoc />
    public event EventHandler? Progressed;

    /// <inheritdoc />
    public event EventHandler<Exception>? Failed;

    /// <inheritdoc />
    public void UpdatePosition(TimeSpan position)
    {
        Interlocked.Exchange(ref _positionTicks, position.Ticks);
    }

    /// <inheritdoc />
    public string? GetTextAt(TimeSpan position, out bool pending)
    {
        var active = SubtitleCueList.ActiveIndices(Cues, position).ToList();
        pending = active.Any(cueIndex => Volatile.Read(ref _translations[cueIndex]) is null);
        var lines = active.Select(cueIndex => Volatile.Read(ref _translations[cueIndex])).OfType<string>().ToList();
        return lines.Count == 0 ? null : string.Join('\n', lines);
    }

    /// <inheritdoc />
    public IReadOnlyList<SubtitleCue> GetTranslatedCues()
    {
        return Cues
            .Select((cue, cueIndex) => cue with { Text = Volatile.Read(ref _translations[cueIndex]) ?? cue.Text })
            .ToList();
    }

    /// <inheritdoc />
    public void Dispose()
    {
        _stop.Cancel();
        _stop.Dispose();
    }

    private async Task RunAsync()
    {
        try
        {
            for (var cueIndex = PickNextCue(); cueIndex != NotFound; cueIndex = PickNextCue())
            {
                var translated = await _translator.TranslateAsync(Cues[cueIndex].Text, _stop.Token)
                    .ConfigureAwait(false);
                Volatile.Write(ref _translations[cueIndex], translated);
                Interlocked.Increment(ref _translatedCount);
                Progressed?.Invoke(this, EventArgs.Empty);
            }
        }
        catch (OperationCanceledException)
        {
            // Session disposed.
        }
        catch (Exception exception)
        {
            Failed?.Invoke(this, exception);
        }
    }

    /// <summary>First untranslated cue from the playback position onward, then wrapping around to the start.</summary>
    private int PickNextCue()
    {
        if (_stop.IsCancellationRequested) return NotFound;
        var position = TimeSpan.FromTicks(Interlocked.Read(ref _positionTicks));
        var start = SubtitleCueList.FindFirstNotEnded(Cues, position);
        for (var offset = 0; offset < Cues.Count; offset++)
        {
            var cueIndex = (start + offset) % Cues.Count;
            if (Volatile.Read(ref _translations[cueIndex]) is null) return cueIndex;
        }

        return NotFound;
    }
}
