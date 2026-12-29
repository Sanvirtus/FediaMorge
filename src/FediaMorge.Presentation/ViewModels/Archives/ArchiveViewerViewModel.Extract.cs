// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Archives.Enums;
using FediaMorge.Presentation.Helpers;

namespace FediaMorge.Presentation.ViewModels.Archives;

/// <summary>Unpacking: everything or the selected rows, next to the archive or into a chosen folder, with progress.</summary>
public sealed partial class ArchiveViewerViewModel
{
    private const double PercentScale = 100;

    private CancellationTokenSource? _cancellation;
    private string? _errorMessage;
    private bool _isWorking;
    private string? _lastDestination;
    private double _progressPercent;
    private string? _statusText;

    public RelayCommand ExtractHereCommand { get; private set; } = null!;

    public RelayCommand CancelCommand { get; private set; } = null!;

    public RelayCommand ShowDestinationCommand { get; private set; } = null!;

    /// <summary>True while unpacking (the buttons are disabled and a progress bar shows).</summary>
    public bool IsWorking
    {
        get => _isWorking;
        private set
        {
            if (!SetProperty(ref _isWorking, value)) return;
            OnPropertyChanged(nameof(IsIdle));
            ExtractHereCommand.NotifyCanExecuteChanged();
        }
    }

    public bool IsIdle => !IsWorking;

    public double ProgressPercent
    {
        get => _progressPercent;
        private set => SetProperty(ref _progressPercent, value);
    }

    /// <summary>"Unpacking… 42 %" or "Unpacked to D:\…".</summary>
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

    /// <summary>The folder unpacked to last; the "Show in Explorer" button opens it.</summary>
    public string? LastDestination
    {
        get => _lastDestination;
        private set
        {
            if (SetProperty(ref _lastDestination, value)) OnPropertyChanged(nameof(HasDestination));
        }
    }

    /// <summary>
    ///     Set by the page: asks what to do with the given number of files that already exist; null cancels.
    /// </summary>
    public Func<int, Task<ExistingFileAction?>>? AskAboutExistingFiles { get; set; }

    public bool HasDestination => LastDestination is not null;

    /// <summary>
    ///     Unpacks <paramref name="selection" /> (or everything when null) into <paramref name="destination" />
    ///     (or a new folder next to the archive, named after it, when null).
    /// </summary>
    public Task ExtractAsync(IReadOnlyList<ArchiveItemViewModel>? selection, string? destination)
    {
        if (Contents is not { } contents) return Task.CompletedTask;
        var target = destination ?? _services.Archives.SuggestExtractFolder(contents.ArchivePath);
        var paths = selection is { Count: > 0 } ? selection.Select(item => item.Entry.Path).ToList() : null;
        return RunAsync(async token =>
        {
            var existingFiles = await ChooseExistingFileActionAsync(contents, paths, target, token);
            var progress = new Progress<double>(done =>
            {
                ProgressPercent = done * PercentScale;
                StatusText = _services.Localization.Format("Archive_Extracting", DisplayFormatter.Percent(done));
            });
            await _services.Archives.ExtractAsync(contents, paths, target, existingFiles, progress, token);
            LastDestination = target;
            StatusText = _services.Localization.Format("Archive_Extracted", target);
        });
    }

    /// <summary>Asks only when files would collide; closing the question cancels unpacking.</summary>
    private async Task<ExistingFileAction> ChooseExistingFileActionAsync(ArchiveContents contents,
        IReadOnlyCollection<string>? paths, string target, CancellationToken cancellationToken)
    {
        var existingFileCount =
            await _services.Archives.CountExistingFilesAsync(contents, paths, target, cancellationToken);
        if (existingFileCount == 0 || AskAboutExistingFiles is not { } ask) return ExistingFileAction.KeepBoth;
        return await ask(existingFileCount) ?? throw new OperationCanceledException();
    }

    private void InitializeExtraction()
    {
        ExtractHereCommand =
            new RelayCommand(() => _services.ReportFailure(ExtractAsync(null, null)), () => !IsWorking);
        CancelCommand = new RelayCommand(() => _cancellation?.Cancel());
        ShowDestinationCommand = new RelayCommand(() =>
        {
            if (LastDestination is { } folder && Directory.Exists(folder)) _services.OpenFolder(folder);
        });
    }

    /// <summary>Runs one archive operation at a time, turning failures into a message and a cancel into silence.</summary>
    private async Task RunAsync(Func<CancellationToken, Task> operation)
    {
        if (IsWorking) return;
        using var cancellation = new CancellationTokenSource();
        _cancellation = cancellation;
        IsWorking = true;
        ErrorMessage = null;
        ProgressPercent = 0;
        try
        {
            await operation(cancellation.Token);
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
            IsWorking = false;
        }
    }
}
