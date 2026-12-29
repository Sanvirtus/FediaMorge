// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Collections.ObjectModel;
using FediaMorge.App.Services;

namespace FediaMorge.App.ViewModels.Skins;

/// <summary>The skin gallery in Settings: choosing, installing, copying and deleting skins.</summary>
public sealed class SkinGalleryViewModel : ObservableObject
{
    private readonly SkinManager _skins;
    private string? _problems;

    /// <summary>Creates the gallery and keeps it in sync with the skin folder.</summary>
    public SkinGalleryViewModel(SkinManager skins)
    {
        _skins = skins;
        skins.GalleryChanged += OnGalleryChanged;
        skins.SkinChanged += OnSkinChanged;
        Refresh();
    }

    /// <summary>Built-in skins first, then the user's.</summary>
    public ObservableCollection<SkinOptionViewModel> Skins { get; } = [];

    /// <summary>Why some skins in the folder could not be loaded; null when all loaded.</summary>
    public string? Problems
    {
        get => _problems;
        private set => SetProperty(ref _problems, value);
    }

    /// <summary>The active skin can be deleted only when it is a user skin.</summary>
    public bool CanDeleteActive => !_skins.Current.IsBuiltIn;

    /// <summary>The folder where user skins live.</summary>
    public string SkinsDirectory => _skins.Skins.UserSkinsDirectory;

    /// <summary>The active skin's name (suggested name for a copy).</summary>
    public string ActiveName => _skins.Current.Name;

    /// <summary>Applies <paramref name="option" /> to the whole app.</summary>
    public void Select(SkinOptionViewModel option)
    {
        _skins.Select(option.Skin.Id);
    }

    /// <summary>Installs a skin archive, folder or skin.json and switches to it.</summary>
    public async Task InstallAsync(string path)
    {
        var installed = await _skins.Skins.InstallAsync(path);
        Refresh();
        _skins.Select(installed.Id);
    }

    /// <summary>Copies the active skin into a new editable skin, switches to it and returns its folder.</summary>
    public async Task<string> CreateCopyAsync(string name)
    {
        var folder = await _skins.Skins.CreateCopyAsync(_skins.Current, name);
        Refresh();
        _skins.Select(Path.GetFileName(folder));
        return folder;
    }

    /// <summary>Deletes the active user skin and returns to the classic skin.</summary>
    public void DeleteActive()
    {
        if (!CanDeleteActive) return;
        var id = _skins.Current.Id;
        _skins.Select("classic");
        _skins.Skins.Delete(id);
        Refresh();
    }

    /// <summary>Stops following the skin manager (when the settings page goes away).</summary>
    public void Detach()
    {
        _skins.GalleryChanged -= OnGalleryChanged;
        _skins.SkinChanged -= OnSkinChanged;
    }

    private void Refresh()
    {
        Skins.Clear();
        foreach (var skin in _skins.Skins.LoadAll())
            Skins.Add(new SkinOptionViewModel(skin) { IsSelected = skin.Id == _skins.Current.Id });
        var problems = _skins.Skins.LoadProblems;
        Problems = problems.Count == 0 ? null : string.Join(Environment.NewLine, problems);
        OnSelectionChanged();
    }

    private void OnSelectionChanged()
    {
        foreach (var option in Skins) option.IsSelected = option.Skin.Id == _skins.Current.Id;
        OnPropertyChanged(nameof(CanDeleteActive));
        OnPropertyChanged(nameof(ActiveName));
    }

    private void OnGalleryChanged(object? sender, EventArgs args)
    {
        Refresh();
    }

    private void OnSkinChanged(object? sender, EventArgs args)
    {
        OnSelectionChanged();
    }
}
