// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Collections.ObjectModel;
using FediaMorge.App.Helpers.Diagnostics;
using FediaMorge.App.Services;
using Microsoft.UI.Dispatching;

namespace FediaMorge.App.ViewModels.Conversion;

/// <summary>
///     The background conversion window: every file sent from the Explorer menu, run a few at a time, with an overall
///     summary. Must be used on the UI thread.
/// </summary>
public sealed class ConversionQueueViewModel : ObservableObject
{
    private const double PercentScale = 100.0;
    private static readonly TimeSpan RefreshInterval = TimeSpan.FromSeconds(1);
    private readonly DispatcherQueueTimer _refreshTimer;

    private readonly AppServices _services;
    private readonly SemaphoreSlim _slots;

    /// <summary>Creates the queue.</summary>
    public ConversionQueueViewModel(AppServices services)
    {
        _services = services;
        _slots = new SemaphoreSlim(Math.Max(1, services.Settings.Current.MaxParallelBackgroundJobs));
        CancelAllCommand = new RelayCommand(CancelAll, () => Jobs.Any(job => job.IsUnfinished));
        _refreshTimer = DispatcherQueue.GetForCurrentThread().CreateGuardedTimer(RefreshInterval, Refresh);
        _refreshTimer.Start();
    }

    public ObservableCollection<ConversionJobViewModel> Jobs { get; } = [];

    public RelayCommand CancelAllCommand { get; }

    /// <summary>"Converting 2 of 5 files", "All conversions finished" or "3 converted, 1 failed".</summary>
    public string HeaderText
    {
        get
        {
            var localization = _services.Localization;
            var failed = Jobs.Count(job => job.IsFailed);
            // The number is the position of the first file still being worked on, so a failed file never inflates it.
            var finishedBeforeFirstUnfinished = Jobs.TakeWhile(job => !job.IsUnfinished).Count();
            if (finishedBeforeFirstUnfinished < Jobs.Count)
                return localization.Format("Queue_HeaderRunning", finishedBeforeFirstUnfinished + 1, Jobs.Count);
            return failed == 0
                ? localization.Get("Queue_HeaderDone")
                : localization.Format("Queue_HeaderProblems", Jobs.Count(job => job.IsCompleted), failed);
        }
    }

    /// <summary>Average progress of all files, 0–100.</summary>
    public double OverallProgress => Jobs.Count == 0 ? 0 : Jobs.Average(job => job.Fraction) * PercentScale;

    public bool HasUnfinishedJobs => Jobs.Any(job => job.IsUnfinished);

    public bool HasFailures => Jobs.Any(job => job.IsFailed);

    /// <summary>Taskbar indicator: paused when every active job is paused, red when something failed.</summary>
    public TaskbarProgressState TaskbarState =>
        !HasUnfinishedJobs
            ? HasFailures ? TaskbarProgressState.Error : TaskbarProgressState.None
            : Jobs.Where(job => job.IsActive).All(job => job.IsPaused) && Jobs.Any(job => job.IsActive)
                ? TaskbarProgressState.Paused
                : TaskbarProgressState.Normal;

    /// <summary>Close the window automatically when everything succeeded; remembered between sessions.</summary>
    public bool CloseWhenFinished
    {
        get => _services.Settings.Current.CloseProgressWindowWhenDone;
        set
        {
            if (value == CloseWhenFinished) return;
            _services.Settings.Current.CloseProgressWindowWhenDone = value;
            _services.Settings.ScheduleSave();
            OnPropertyChanged();
        }
    }

    /// <summary>Raised once every job has finished (completed, failed or cancelled).</summary>
    public event EventHandler? AllFinished;

    /// <summary>Adds a file and starts it as soon as a slot is free.</summary>
    public void Enqueue(string inputPath, string formatId)
    {
        var job = new ConversionJobViewModel(inputPath, formatId);
        job.StateChanged += (_, _) => Refresh();
        Jobs.Add(job);
        Refresh();
        RunWhenSlotIsFreeAsync(job).ReportFailure();
    }

    /// <summary>Stops every queued and running job.</summary>
    public void CancelAll()
    {
        foreach (var job in Jobs.Where(job => job.IsUnfinished).ToList()) job.Cancel();
    }

    private async Task RunWhenSlotIsFreeAsync(ConversionJobViewModel job)
    {
        await _slots.WaitAsync();
        try
        {
            await job.RunAsync(_services.Conversion);
        }
        finally
        {
            _slots.Release();
            Refresh();
            if (!HasUnfinishedJobs) AllFinished?.Invoke(this, EventArgs.Empty);
        }
    }

    private void Refresh()
    {
        foreach (var job in Jobs) job.RefreshDetail();
        foreach (var name in new[]
                 {
                     nameof(HeaderText), nameof(OverallProgress), nameof(HasUnfinishedJobs), nameof(HasFailures),
                     nameof(TaskbarState)
                 })
            OnPropertyChanged(name);
        CancelAllCommand.NotifyCanExecuteChanged();
    }
}
