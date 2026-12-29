// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Text.Json;
using FediaMorge.Common.Helpers;
using FediaMorge.Skins.Helpers;

namespace FediaMorge.Skins.Services;

/// <summary>Loads, installs, copies and deletes skins, and watches the user skin folder for live edits.</summary>
public sealed class SkinService : ISkinService, IDisposable
{
    private static readonly TimeSpan ChangeDelay = TimeSpan.FromMilliseconds(400);

    private readonly List<string> _loadProblems = [];
    private Timer? _changeTimer;
    private FileSystemWatcher? _watcher;

    /// <summary>Creates the service for the default folder.</summary>
    public SkinService()
        : this(Path.Combine(AppPaths.RoamingDataDirectory, "Skins"))
    {
    }

    /// <summary>Creates the service for <paramref name="userSkinsDirectory" /> (used by tests).</summary>
    public SkinService(string userSkinsDirectory)
    {
        UserSkinsDirectory = userSkinsDirectory;
    }

    /// <inheritdoc />
    public void Dispose()
    {
        _watcher?.Dispose();
        _changeTimer?.Dispose();
    }

    /// <inheritdoc />
    public string UserSkinsDirectory { get; }

    /// <inheritdoc />
    public IReadOnlyList<string> LoadProblems => _loadProblems;

    /// <inheritdoc />
    public event EventHandler? SkinsChanged;

    /// <inheritdoc />
    public IReadOnlyList<SkinDefinition> LoadAll()
    {
        _loadProblems.Clear();
        var userSkins = new List<SkinDefinition>();
        if (Directory.Exists(UserSkinsDirectory))
        {
            foreach (var folder in Directory.EnumerateDirectories(UserSkinsDirectory))
            {
                if (TryLoadFolder(folder, out var skin))
                    userSkins.Add(skin);
            }
        }

        var visibleUserSkins = userSkins.Where(skin => !BuiltInSkinCatalog.Contains(skin.Id))
            .OrderBy(skin => skin.Name, StringComparer.CurrentCultureIgnoreCase);
        return [.. BuiltInSkinCatalog.All, .. visibleUserSkins];
    }

    /// <inheritdoc />
    public SkinDefinition Find(string? id)
    {
        return LoadAll().FirstOrDefault(skin => string.Equals(skin.Id, id, StringComparison.OrdinalIgnoreCase))
               ?? BuiltInSkinCatalog.All[0];
    }

    /// <inheritdoc />
    public async Task<SkinDefinition> InstallAsync(string path, CancellationToken cancellationToken = default)
    {
        var scratch = Path.Combine(Path.GetTempPath(), "FediaMorge", "skin-" + Guid.NewGuid().ToString("N"));
        try
        {
            var sourceFolder = SkinPackage.LocateSkinFolder(path, scratch);
            var json = await File.ReadAllTextAsync(Path.Combine(sourceFolder, SkinJson.FileName), cancellationToken)
                .ConfigureAwait(false);
            var skin = SkinValidator.Normalize(SkinJson.Parse(json));
            if (BuiltInSkinCatalog.Contains(skin.Id))
            {
                throw new InvalidDataException(
                    $"\"{skin.Id}\" is the id of a built-in skin; give your skin its own id.");
            }

            var target = Path.Combine(UserSkinsDirectory, skin.Id);
            if (!string.Equals(Path.TrimEndingDirectorySeparator(Path.GetFullPath(sourceFolder)),
                    Path.TrimEndingDirectorySeparator(Path.GetFullPath(target)), FileNameComparison.Comparison))
            {
                if (Directory.Exists(target)) Directory.Delete(target, true);
                SkinPackage.CopyFolder(sourceFolder, target);
            }

            return skin with { Directory = target };
        }
        finally
        {
            if (Directory.Exists(scratch)) Directory.Delete(scratch, true);
        }
    }

    /// <inheritdoc />
    public void Delete(string id)
    {
        if (BuiltInSkinCatalog.Contains(id)) throw new InvalidOperationException("Built-in skins cannot be deleted.");
        var folder = LoadAll().FirstOrDefault(skin => skin.Id == id)?.Directory;
        if (folder is not null && Directory.Exists(folder)) Directory.Delete(folder, true);
    }

    /// <inheritdoc />
    public async Task<string> CreateCopyAsync(SkinDefinition source, string name,
        CancellationToken cancellationToken = default)
    {
        var id = CreateUniqueId(name);
        var target = Path.Combine(UserSkinsDirectory, id);
        if (source.Directory is not null && Directory.Exists(source.Directory))
            SkinPackage.CopyFolder(source.Directory, target);
        Directory.CreateDirectory(target);

        var copy = source with { Id = id, Name = name.Trim(), Version = "1.0", Description = source.Description };
        await File.WriteAllTextAsync(Path.Combine(target, SkinJson.FileName), SkinJson.Write(copy), cancellationToken)
            .ConfigureAwait(false);
        return target;
    }

    /// <inheritdoc />
    public void StartWatching()
    {
        if (_watcher is not null) return;
        Directory.CreateDirectory(UserSkinsDirectory);
        _changeTimer = new Timer(_ => SkinsChanged?.Invoke(this, EventArgs.Empty));
        _watcher = new FileSystemWatcher(UserSkinsDirectory)
        {
            IncludeSubdirectories = true,
            NotifyFilter = NotifyFilters.FileName | NotifyFilters.DirectoryName | NotifyFilters.LastWrite |
                           NotifyFilters.Size
        };
        FileSystemEventHandler restart = (_, _) => _changeTimer.Change(ChangeDelay, Timeout.InfiniteTimeSpan);
        _watcher.Changed += restart;
        _watcher.Created += restart;
        _watcher.Deleted += restart;
        _watcher.Renamed += (_, _) => _changeTimer.Change(ChangeDelay, Timeout.InfiniteTimeSpan);
        _watcher.EnableRaisingEvents = true;
    }

    private bool TryLoadFolder(string folder, out SkinDefinition skin)
    {
        skin = null!;
        var file = Path.Combine(folder, SkinJson.FileName);
        if (!File.Exists(file)) return false;
        try
        {
            skin = SkinValidator.Normalize(SkinJson.Parse(File.ReadAllText(file))) with { Directory = folder };
            return true;
        }
        catch (Exception exception) when (exception is JsonException or InvalidDataException or IOException
                                              or UnauthorizedAccessException)
        {
            _loadProblems.Add($"{Path.GetFileName(folder)}: {exception.Message}");
            return false;
        }
    }

    /// <summary>"My Pink Skin" → "my-pink-skin", made unique among installed skins.</summary>
    private string CreateUniqueId(string name)
    {
        const int MaximumIdLength = 40;
        var slug = new string(name.Trim().ToLowerInvariant()
            .Select(character => char.IsAsciiLetterOrDigit(character) ? character : '-').ToArray()).Trim('-');
        if (slug.Length == 0) slug = "my-skin";
        if (slug.Length > MaximumIdLength) slug = slug[..MaximumIdLength].Trim('-');

        var taken = LoadAll().Select(skin => skin.Id).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var candidate = slug;
        for (var number = 2;
             taken.Contains(candidate) || Directory.Exists(Path.Combine(UserSkinsDirectory, candidate));
             number++)
            candidate = $"{slug}-{number}";
        return candidate;
    }
}
