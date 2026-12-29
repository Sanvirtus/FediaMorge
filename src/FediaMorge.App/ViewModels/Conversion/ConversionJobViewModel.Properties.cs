// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.App.Enums;

namespace FediaMorge.App.ViewModels.Conversion;

/// <summary>Bindable state of a background conversion job.</summary>
public sealed partial class ConversionJobViewModel
{
    public ConversionJobState State
    {
        get => _state;
        private set
        {
            if (!SetProperty(ref _state, value)) return;
            foreach (var name in new[]
                     {
                         nameof(IsActive), nameof(IsUnfinished), nameof(IsPaused), nameof(IsCompleted),
                         nameof(IsFailed), nameof(CanPause), nameof(PauseResumeGlyph), nameof(ProgressValue),
                         nameof(IsKindIconVisible)
                     })
                OnPropertyChanged(name);
            RunOnUiThread(() =>
            {
                PauseResumeCommand.NotifyCanExecuteChanged();
                CancelCommand.NotifyCanExecuteChanged();
            });
            StateChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    /// <summary>0–100; a finished job shows a full bar (red when it failed).</summary>
    public double ProgressValue => IsCompleted || IsFailed ? PercentScale : _fraction * PercentScale;

    /// <summary>0..1, for the overall progress.</summary>
    public double Fraction => IsUnfinished ? _fraction : 1;

    /// <summary>"37.4 % · 05:12 elapsed · about 08:40 left", or the outcome once finished.</summary>
    public string DetailText
    {
        get => _detailText;
        private set => SetProperty(ref _detailText, value);
    }

    /// <summary>Converting or paused.</summary>
    public bool IsActive => State is ConversionJobState.Running or ConversionJobState.Paused;

    /// <summary>Queued, converting or paused.</summary>
    public bool IsUnfinished =>
        State is ConversionJobState.Queued or ConversionJobState.Running or ConversionJobState.Paused;

    public bool IsPaused => State == ConversionJobState.Paused;

    public bool IsCompleted => State == ConversionJobState.Completed;

    public bool IsFailed => State == ConversionJobState.Failed;

    /// <summary>The media-kind icon gives way to a check mark or an error mark once the job ends.</summary>
    public bool IsKindIconVisible => !IsCompleted && !IsFailed;

    /// <summary>Only videos can be paused (images convert in a moment).</summary>
    public bool CanPause => IsActive && KindGlyph == VideoGlyph;

    /// <summary>Play while paused, Pause while running.</summary>
    public string PauseResumeGlyph => IsPaused ? "" : "";

    /// <summary>The converted file, once completed.</summary>
    public string? OutputPath => _outputPath;

    /// <summary>Raised whenever <see cref="State" /> changes.</summary>
    public event EventHandler? StateChanged;
}
