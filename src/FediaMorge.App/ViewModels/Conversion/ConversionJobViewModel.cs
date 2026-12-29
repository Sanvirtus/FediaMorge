// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.App.Enums;
using FediaMorge.App.Helpers;
using FediaMorge.Common.Helpers;
using FediaMorge.Common.Services;

namespace FediaMorge.App.ViewModels.Conversion;

/// <summary>One file in the background conversion window: progress, time estimate and its own controls.</summary>
public sealed partial class ConversionJobViewModel : ObservableObject
{
    private const double PercentScale = 100.0;
    private const string ImageGlyph = "";
    private const string VideoGlyph = "";
    private readonly CancellationTokenSource _cancellation = new();

    private readonly ProgressEstimator _estimator = new();
    private readonly ConversionPauseSignal _pauseSignal = new();
    private string _detailText;
    private double _fraction;
    private string? _outputPath;
    private ConversionJobState _state = ConversionJobState.Queued;

    /// <summary>Creates a queued job.</summary>
    public ConversionJobViewModel(string inputPath, string formatId)
    {
        InputPath = inputPath;
        FormatId = formatId;
        var kind = MediaFormats.DetectKind(inputPath);
        KindGlyph = kind == MediaKind.Image ? ImageGlyph : VideoGlyph;
        TargetLabel = "→ " + (MediaFormats.Find(kind, formatId)?.DisplayName ?? formatId.ToUpperInvariant());
        _detailText = Loc.Get("Queue_Waiting");

        PauseResumeCommand = new RelayCommand(TogglePause, () => CanPause);
        CancelCommand = new RelayCommand(Cancel, () => IsUnfinished);
        OpenFolderCommand = new RelayCommand(() => ShellLauncher.RevealInExplorer(_outputPath!),
            () => _outputPath is not null);
        OpenFileCommand = new RelayCommand(() => ShellLauncher.OpenFile(_outputPath!), () => _outputPath is not null);
    }

    public string InputPath { get; }

    public string FormatId { get; }

    public string FileName => Path.GetFileName(InputPath);

    /// <summary>"→ WebP".</summary>
    public string TargetLabel { get; }

    /// <summary>Image or video icon.</summary>
    public string KindGlyph { get; }

    public RelayCommand PauseResumeCommand { get; }

    public RelayCommand CancelCommand { get; }

    public RelayCommand OpenFolderCommand { get; }

    public RelayCommand OpenFileCommand { get; }

    private static LocalizationService Loc => LocalizationService.Instance;

    /// <summary>Converts the file. Never throws: the outcome is reflected in <see cref="State" />.</summary>
    public async Task RunAsync(IMediaConversionService conversion)
    {
        if (State != ConversionJobState.Queued) return;
        State = ConversionJobState.Running;
        _estimator.Start();
        try
        {
            var progress = new Progress<ConversionProgress>(report => SetFraction(report.Fraction ?? 0));
            var result =
                await conversion.ConvertAsync(InputPath, FormatId, progress, _pauseSignal, _cancellation.Token);
            Complete(result);
        }
        catch (OperationCanceledException)
        {
            Finish(ConversionJobState.Cancelled, Loc.Get("Queue_Cancelled"));
        }
        catch (Exception exception)
        {
            Finish(ConversionJobState.Failed, Loc.Format("Queue_Failed", exception.Message));
        }
    }

    /// <summary>Refreshes the elapsed/remaining text (called once per second by the queue).</summary>
    public void RefreshDetail()
    {
        if (IsActive) DetailText = _estimator.Describe(_fraction, State == ConversionJobState.Paused);
    }

    /// <summary>Stops the job (or removes it from the waiting list).</summary>
    public void Cancel()
    {
        if (State == ConversionJobState.Queued) Finish(ConversionJobState.Cancelled, Loc.Get("Queue_Cancelled"));
        else if (IsActive) _cancellation.Cancel();
    }

    private void SetFraction(double fraction)
    {
        _fraction = Math.Clamp(fraction, 0, 1);
        OnPropertyChanged(nameof(ProgressValue));
        RefreshDetail();
    }

    private void Complete(ConversionResult result)
    {
        _outputPath = result.OutputPath;
        _fraction = 1;
        OnPropertyChanged(nameof(ProgressValue));
        var size = File.Exists(result.OutputPath)
            ? DisplayFormatter.FileSize(new FileInfo(result.OutputPath).Length)
            : string.Empty;
        var warning = result.Warnings.Count > 0 ? " · " + result.Warnings[0] : string.Empty;
        Finish(ConversionJobState.Completed,
            Loc.Format("Queue_Done", Path.GetFileName(result.OutputPath), size) + warning);
    }

    private void Finish(ConversionJobState state, string detail)
    {
        _estimator.Stop();
        _pauseSignal.Resume();
        DetailText = detail;
        State = state;
        OpenFolderCommand.NotifyCanExecuteChanged();
        OpenFileCommand.NotifyCanExecuteChanged();
    }

    private void TogglePause()
    {
        if (State == ConversionJobState.Paused)
        {
            _pauseSignal.Resume();
            _estimator.Resume();
            State = ConversionJobState.Running;
        }
        else
        {
            _pauseSignal.Pause();
            _estimator.Pause();
            State = ConversionJobState.Paused;
        }

        RefreshDetail();
    }
}
