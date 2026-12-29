// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Services;

namespace FediaMorge.Desktop.ViewModels;

/// <summary>Saving the current song as a file.</summary>
public sealed partial class GeneratorViewModel
{
    private bool _isSaving;
    private string? _saveStatus;

    /// <summary>True when a song can be saved now.</summary>
    public bool CanSave => HasSong && !_isSaving;

    /// <summary>Progress of saving, or its result.</summary>
    public string? SaveStatus
    {
        get => _saveStatus;
        private set => SetProperty(ref _saveStatus, value);
    }

    /// <summary>A file name for the current song, without characters a file system may refuse.</summary>
    public string SuggestedFileName => Song is { } song
        ? string.Concat($"{song.Title} ({GenreName(song.Genre)})".Split('/', '\\', ':', '*', '?', '"', '<', '>', '|'))
        : "Fedia Morge";

    /// <summary>The formats to save as, the one used last first; without ffmpeg only WAV.</summary>
    public IReadOnlyList<MediaFormat> SaveFormats => _services.MusicGenerator.SaveFormats
        .OrderByDescending(format => format.Id == _settings.GeneratorSaveFormat).ToList();

    /// <summary>Saves the current song; the ending of the file chooses the format.</summary>
    public async Task SaveAsync(string path)
    {
        if (Song is not { } song || _isSaving) return;
        var format = SaveFormats.FirstOrDefault(format => path.EndsWith(format.Extension,
            StringComparison.OrdinalIgnoreCase)) ?? MusicGeneratorService.WaveFormat;
        _settings.GeneratorSaveFormat = format.Id;
        _services.Settings.ScheduleSave();
        SetSaving(true);
        try
        {
            var progress = new Progress<double>(done =>
            {
                if (_isSaving) SaveStatus = _services.Localization.Format("Generator_Saving", done);
            });
            await _services.MusicGenerator.SaveAsync(song, path, format, progress);
            SetSaving(false);
            SaveStatus = _services.Localization.Format("Generator_Saved", Path.GetFileName(path));
        }
        catch
        {
            SaveStatus = null;
            throw;
        }
        finally
        {
            SetSaving(false);
        }
    }

    private void SetSaving(bool isSaving)
    {
        _isSaving = isSaving;
        OnPropertyChanged(nameof(CanSave));
    }
}
