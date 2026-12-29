// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Collections.ObjectModel;
using FediaMorge.Common.Helpers;

namespace FediaMorge.Presentation.ViewModels.Archives;

/// <summary>
///     The "Compress" window: the files and folders to pack, the format, how hard to compress and where the archive goes.
///     This file holds the choices; the other part runs the packing.
/// </summary>
public sealed partial class CreateArchiveViewModel : ObservableObject
{
    private static readonly ArchiveCompressionLevel[] Levels =
    [
        ArchiveCompressionLevel.Store, ArchiveCompressionLevel.Fastest, ArchiveCompressionLevel.Normal,
        ArchiveCompressionLevel.Maximum, ArchiveCompressionLevel.Ultra
    ];

    private readonly IPresentationServices _services;
    private bool _isOutputChosen;
    private string? _outputPath;
    private int _selectedFormatIndex;
    private int _selectedLevelIndex = Array.IndexOf(Levels, ArchiveCompressionLevel.Normal);

    /// <summary>Creates the window state with <paramref name="initialSources" /> already in the list.</summary>
    public CreateArchiveViewModel(IPresentationServices services, IEnumerable<string> initialSources)
    {
        _services = services;
        Formats = services.Archives.CreatableFormats;
        FormatNames = Formats.Select(format => $"{format.DisplayName} (*{format.Extension})").ToList();
        LevelNames = Levels.Select(level => services.Localization.Get("Archive_Level_" + level)).ToList();
        InitializeCreation();
        Sources.CollectionChanged += (_, _) => OnSourcesChanged();
        AddSources(initialSources);
    }

    /// <summary>The files and folders to pack.</summary>
    public ObservableCollection<ArchiveSourceItem> Sources { get; } = [];

    public IReadOnlyList<ArchiveFormat> Formats { get; }

    /// <summary>"ZIP (*.zip)", "TAR + Brotli (*.tar.br)", …</summary>
    public IReadOnlyList<string> FormatNames { get; }

    /// <summary>"Store", "Fastest", "Normal", "Maximum", "Ultra" in the user's language.</summary>
    public IReadOnlyList<string> LevelNames { get; }

    public int SelectedFormatIndex
    {
        get => _selectedFormatIndex;
        set
        {
            if (value < 0 || !SetProperty(ref _selectedFormatIndex, value)) return;
            if (_isOutputChosen && OutputPath is { } chosen)
                OutputPath = _services.Archives.FreeArchivePath(StripArchiveExtension(chosen), SelectedFormat);
            else SuggestOutput();
        }
    }

    public int SelectedLevelIndex
    {
        get => _selectedLevelIndex;
        set
        {
            if (value >= 0) SetProperty(ref _selectedLevelIndex, value);
        }
    }

    public ArchiveFormat SelectedFormat => Formats[Math.Clamp(SelectedFormatIndex, 0, Formats.Count - 1)];

    public ArchiveCompressionLevel SelectedLevel => Levels[Math.Clamp(SelectedLevelIndex, 0, Levels.Length - 1)];

    /// <summary>The archive to write; suggested next to the first source until the user picks a path.</summary>
    public string? OutputPath
    {
        get => _outputPath;
        private set
        {
            if (SetProperty(ref _outputPath, value)) CreateCommand.NotifyCanExecuteChanged();
        }
    }

    public bool HasNoSources => Sources.Count == 0;

    /// <summary>The name the save dialog suggests.</summary>
    public string SuggestedFileName =>
        OutputPath is null ? string.Empty : StripArchiveExtension(Path.GetFileName(OutputPath));

    private List<string> SourcePaths => Sources.Select(item => item.FullPath).ToList();

    /// <summary>Adds files or folders, skipping ones already in the list.</summary>
    public void AddSources(IEnumerable<string> paths)
    {
        foreach (var path in paths.Select(Path.GetFullPath))
        {
            var isFolder = Directory.Exists(path);
            if ((isFolder || File.Exists(path)) && !Sources.Any(item =>
                    string.Equals(item.FullPath, path, FileNameComparison.Comparison)))
                Sources.Add(new ArchiveSourceItem(path, isFolder));
        }
    }

    /// <summary>Removes <paramref name="items" /> from the list.</summary>
    public void RemoveSources(IEnumerable<ArchiveSourceItem> items)
    {
        foreach (var item in items.ToList()) Sources.Remove(item);
    }

    /// <summary>The user chose where to save; the extension follows the format from now on.</summary>
    public void ChooseOutput(string path)
    {
        _isOutputChosen = true;
        OutputPath = path.EndsWith(SelectedFormat.Extension, StringComparison.OrdinalIgnoreCase)
            ? path
            : _services.Archives.FreeArchivePath(StripArchiveExtension(path), SelectedFormat);
    }

    private void OnSourcesChanged()
    {
        OnPropertyChanged(nameof(HasNoSources));
        if (!_isOutputChosen) SuggestOutput();
        CreateCommand.NotifyCanExecuteChanged();
    }

    private void SuggestOutput()
    {
        OutputPath = Sources.Count == 0 ? null : _services.Archives.SuggestArchivePath(SourcePaths, SelectedFormat);
    }

    /// <summary>"photos.tar.gz" → "photos": drops whichever creatable format's extension the path ends with.</summary>
    private string StripArchiveExtension(string path)
    {
        var extension = Formats.SelectMany(format => format.Extensions)
            .Where(candidate => path.EndsWith(candidate, StringComparison.OrdinalIgnoreCase))
            .MaxBy(candidate => candidate.Length);
        return extension is null ? path : path[..^extension.Length];
    }
}
