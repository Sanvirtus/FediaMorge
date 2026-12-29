// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Presentation.Helpers;

namespace FediaMorge.Presentation.ViewModels.Conversion;

/// <summary>Progress, elapsed/remaining time and pause/resume of the running conversion.</summary>
public sealed partial class ConversionViewModel
{
    private const double PercentScale = 100.0;
    private static readonly TimeSpan ProgressRefreshInterval = TimeSpan.FromSeconds(1);

    private readonly ProgressEstimator _estimator = new();
    private readonly Timer _progressRefreshTimer;
    private bool _isPaused;
    private bool _isRunning;
    private double _lastFraction;
    private ConversionPauseSignal _pauseSignal = new();
    private string? _progressText;
    private double _progressValue;

    public bool IsRunning
    {
        get => _isRunning;
        private set => SetProperty(ref _isRunning, value);
    }

    public bool IsPaused
    {
        get => _isPaused;
        private set
        {
            if (!SetProperty(ref _isPaused, value)) return;
            OnPropertyChanged(nameof(PauseResumeLabel));
            OnPropertyChanged(nameof(PauseResumeGlyph));
            OnPropertyChanged(nameof(TaskbarState));
        }
    }

    /// <summary>"Pause" or "Resume".</summary>
    public string PauseResumeLabel => _services.Localization.Get(IsPaused ? "Convert_Resume" : "Convert_Pause");

    /// <summary>Segoe Fluent Icons: Play while paused, Pause while running.</summary>
    public string PauseResumeGlyph => IsPaused ? "" : "";

    /// <summary>0–100.</summary>
    public double ProgressValue
    {
        get => _progressValue;
        private set => SetProperty(ref _progressValue, value);
    }

    /// <summary>"37.4 % · 05:12 elapsed · about 08:40 left".</summary>
    public string? ProgressText
    {
        get => _progressText;
        private set => SetProperty(ref _progressText, value);
    }

    /// <summary>What the taskbar button should show.</summary>
    public TaskbarProgressState TaskbarState =>
        !IsRunning ? TaskbarProgressState.None : IsPaused ? TaskbarProgressState.Paused : TaskbarProgressState.Normal;

    private Timer CreateProgressRefreshTimer()
    {
        // Keeps "elapsed" ticking even when an encoder reports progress only rarely.
        return new Timer(_ => RunOnUiThread(() =>
        {
            if (IsRunning) ProgressText = _estimator.Describe(_lastFraction, IsPaused);
        }));
    }

    private void BeginProgress()
    {
        _pauseSignal = new ConversionPauseSignal();
        IsPaused = false;
        ResetProgress();
        _estimator.Start();
        _progressRefreshTimer.Change(ProgressRefreshInterval, ProgressRefreshInterval);
        SetRunning(true);
    }

    private void UpdateProgress(double fraction)
    {
        _lastFraction = Math.Clamp(fraction, 0, 1);
        ProgressValue = _lastFraction * PercentScale;
        ProgressText = _estimator.Describe(_lastFraction, IsPaused);
    }

    private void ResetProgress()
    {
        _lastFraction = 0;
        ProgressValue = 0;
        ProgressText = null;
    }

    private void EndProgress()
    {
        _estimator.Stop();
        _progressRefreshTimer.Change(Timeout.InfiniteTimeSpan, Timeout.InfiniteTimeSpan);
        _pauseSignal.Resume(); // never leave a worker blocked
        IsPaused = false;
        SetRunning(false);
    }

    private void TogglePause()
    {
        if (IsPaused)
        {
            _pauseSignal.Resume();
            _estimator.Resume();
        }
        else
        {
            _pauseSignal.Pause();
            _estimator.Pause();
        }

        IsPaused = _pauseSignal.IsPaused;
        ProgressText = _estimator.Describe(_lastFraction, IsPaused);
    }

    private void SetRunning(bool isRunning)
    {
        IsRunning = isRunning;
        OnPropertyChanged(nameof(TaskbarState));
        StartCommand.NotifyCanExecuteChanged();
        CancelCommand.NotifyCanExecuteChanged();
        PauseResumeCommand.NotifyCanExecuteChanged();
    }
}
