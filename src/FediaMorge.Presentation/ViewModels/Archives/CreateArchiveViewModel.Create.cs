// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Diagnostics;
using FediaMorge.Presentation.Helpers;

namespace FediaMorge.Presentation.ViewModels.Archives;

/// <summary>Packing: runs the archiver with progress, cancel, and a "show in folder" button when done.</summary>
public sealed partial class CreateArchiveViewModel
{
    private const double PercentScale = 100;

    private CancellationTokenSource? _cancellation;
    private string? _createdPath;
    private string? _errorMessage;
    private bool _isRunning;
    private double _progressValue;
    private string? _statusText;

    public RelayCommand CreateCommand { get; private set; } = null!;

    public RelayCommand CancelCommand { get; private set; } = null!;

    public RelayCommand ShowArchiveCommand { get; private set; } = null!;

    public bool IsRunning
    {
        get => _isRunning;
        private set
        {
            if (!SetProperty(ref _isRunning, value)) return;
            OnPropertyChanged(nameof(IsIdle));
            CreateCommand.NotifyCanExecuteChanged();
            CancelCommand.NotifyCanExecuteChanged();
        }
    }

    public bool IsIdle => !IsRunning;

    /// <summary>0–100.</summary>
    public double ProgressValue
    {
        get => _progressValue;
        private set => SetProperty(ref _progressValue, value);
    }

    /// <summary>"Packing… 42 %" or "Done: 12 MB".</summary>
    public string? StatusText
    {
        get => _statusText;
        private set => SetProperty(ref _statusText, value);
    }

    public string? ErrorMessage
    {
        get => _errorMessage;
        set => SetProperty(ref _errorMessage, value);
    }

    public bool HasCreated => _createdPath is not null;

    private void InitializeCreation()
    {
        CreateCommand = new RelayCommand(() => _services.ReportFailure(CreateAsync()),
            () => !IsRunning && Sources.Count > 0 && OutputPath is not null);
        CancelCommand = new RelayCommand(() => _cancellation?.Cancel(), () => IsRunning);
        ShowArchiveCommand = new RelayCommand(ShowArchive);
    }

    /// <summary>Packs the sources; the archive appears only once it is complete.</summary>
    public async Task CreateAsync()
    {
        if (IsRunning || OutputPath is not { } output || Sources.Count == 0) return;
        var options = new ArchiveCreateOptions
            { Sources = SourcePaths, OutputPath = output, Format = SelectedFormat, Level = SelectedLevel };
        using var cancellation = new CancellationTokenSource();
        _cancellation = cancellation;
        SetCreated(null);
        ErrorMessage = null;
        ProgressValue = 0;
        IsRunning = true;
        var stopwatch = Stopwatch.StartNew();
        try
        {
            var progress = new Progress<double>(done =>
            {
                ProgressValue = done * PercentScale;
                StatusText = _services.Localization.Format("Archive_Packing", DisplayFormatter.Percent(done));
            });
            await _services.Archives.CreateAsync(options, progress, cancellation.Token);
            ProgressValue = PercentScale;
            SetCreated(output);
            StatusText = _services.Localization.Format("Archive_Created", Path.GetFileName(output),
                DisplayFormatter.FileSize(new FileInfo(output).Length), DisplayFormatter.Time(stopwatch.Elapsed));
        }
        catch (OperationCanceledException)
        {
            StatusText = _services.Localization.Get("Archive_Cancelled");
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException
                                              or InvalidDataException or NotSupportedException)
        {
            StatusText = null;
            ErrorMessage = exception.Message;
        }
        finally
        {
            _cancellation = null;
            IsRunning = false;
        }
    }

    private void SetCreated(string? path)
    {
        _createdPath = path;
        OnPropertyChanged(nameof(HasCreated));
    }

    private void ShowArchive()
    {
        if (_createdPath is { } path && File.Exists(path)) _services.RevealFile(path);
    }
}
