// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.App.Helpers.Diagnostics;
using FediaMorge.App.Helpers.Skins;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;

namespace FediaMorge.App.Services;

/// <summary>
///     The active skin: applies its resources to the whole app, remembers the choice, and follows live edits of user
///     skins (saving skin.json in an editor updates the open windows a moment later).
/// </summary>
public sealed class SkinManager(ISkinService skins, ISettingsService settings)
{
    private ResourceDictionary? _appliedResources;
    private DispatcherQueue? _dispatcherQueue;

    /// <summary>The active skin.</summary>
    public SkinDefinition Current { get; private set; } = new();

    /// <summary>The skin gallery service.</summary>
    public ISkinService Skins => skins;

    /// <summary>Light or dark controls: the skin's choice, or the user's theme setting for skins that leave it open.</summary>
    public AppTheme EffectiveTheme => Current.BaseTheme == AppTheme.System ? settings.Current.Theme : Current.BaseTheme;

    /// <summary>Raised on the UI thread after another skin (or a new version of the active one) was applied.</summary>
    public event EventHandler? SkinChanged;

    /// <summary>Raised on the UI thread when skins were added, removed or edited in the user skin folder.</summary>
    public event EventHandler? GalleryChanged;

    /// <summary>Applies the saved skin and starts following the skin folder. Call once on the UI thread.</summary>
    public void Initialize()
    {
        _dispatcherQueue = DispatcherQueue.GetForCurrentThread();
        Current = skins.Find(settings.Current.SkinId);
        ApplyResources();
        skins.SkinsChanged += OnSkinsChanged;
        try
        {
            skins.StartWatching();
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException)
        {
            DiagnosticLog.Write($"skin folder not watched: {exception.Message}");
        }
    }

    /// <summary>Switches to the skin <paramref name="id" /> and remembers it.</summary>
    public void Select(string id)
    {
        Current = skins.Find(id);
        settings.Current.SkinId = Current.Id;
        settings.ScheduleSave();
        ApplyResources();
        SkinChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Re-reads the active skin from disk (after it was edited) and applies it.</summary>
    public void Reload()
    {
        Select(Current.Id);
    }

    private void ApplyResources()
    {
        var merged = Application.Current.Resources.MergedDictionaries;
        if (_appliedResources is not null) merged.Remove(_appliedResources);
        _appliedResources = SkinResourceBuilder.Build(Current);
        merged.Add(_appliedResources);
    }

    private void OnSkinsChanged(object? sender, EventArgs args)
    {
        _dispatcherQueue?.EnqueueGuarded(() =>
        {
            GalleryChanged?.Invoke(this, EventArgs.Empty);
            if (!Current.IsBuiltIn) Reload();
        });
    }
}
