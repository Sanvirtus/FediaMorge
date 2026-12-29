// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Skins.Interfaces;

/// <summary>
///     The skin gallery: the built-in skins plus the user's skins, each a folder with a skin.json in
///     %APPDATA%\FediaMorge\Skins.
/// </summary>
public interface ISkinService
{
    /// <summary>The folder holding user skins (created on demand).</summary>
    string UserSkinsDirectory { get; }

    /// <summary>Problems found while loading user skins, e.g. "my-skin: … is not a color".</summary>
    IReadOnlyList<string> LoadProblems { get; }

    /// <summary>Raised (on a background thread, debounced) when files in <see cref="UserSkinsDirectory" /> change.</summary>
    event EventHandler? SkinsChanged;

    /// <summary>Loads every skin: built-in ones first, then user skins by name.</summary>
    IReadOnlyList<SkinDefinition> LoadAll();

    /// <summary>The skin with <paramref name="id" />, or the classic skin when it does not exist (any more).</summary>
    SkinDefinition Find(string? id);

    /// <summary>
    ///     Installs a skin from a .zip/.fmskin archive, a skin folder or a skin.json file; returns the installed skin.
    ///     An installed skin with the same id is replaced; built-in ids cannot be taken.
    /// </summary>
    Task<SkinDefinition> InstallAsync(string path, CancellationToken cancellationToken = default);

    /// <summary>Deletes a user skin (built-in skins cannot be deleted).</summary>
    void Delete(string id);

    /// <summary>
    ///     Copies <paramref name="source" /> into a new editable user skin named <paramref name="name" />; returns its
    ///     folder.
    /// </summary>
    Task<string> CreateCopyAsync(SkinDefinition source, string name, CancellationToken cancellationToken = default);

    /// <summary>Starts watching the user skin folder for changes (for live editing of skins).</summary>
    void StartWatching();
}
