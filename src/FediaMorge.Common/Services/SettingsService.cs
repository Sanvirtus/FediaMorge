// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Text.Json;
using System.Text.Json.Serialization;
using FediaMorge.Common.Helpers;

namespace FediaMorge.Common.Services;

/// <summary>Loads and saves <see cref="AppSettings" /> as JSON in %APPDATA%\FediaMorge\settings.json.</summary>
public sealed class SettingsService : ISettingsService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    private static readonly TimeSpan SaveDelay = TimeSpan.FromMilliseconds(600);

    private readonly SemaphoreSlim _saveLock = new(1, 1);
    private readonly Lock _scheduleLock = new();
    private CancellationTokenSource? _pendingSave;

    /// <summary>Creates a service for the default settings location.</summary>
    public SettingsService()
        : this(Path.Combine(AppPaths.RoamingDataDirectory, "settings.json"))
    {
    }

    /// <summary>Creates a service for a custom settings file (used by tests).</summary>
    public SettingsService(string filePath)
    {
        FilePath = filePath;
    }

    /// <inheritdoc />
    public void ScheduleSave()
    {
        CancellationTokenSource pending;
        lock (_scheduleLock)
        {
            _pendingSave?.Cancel();
            _pendingSave = pending = new CancellationTokenSource();
        }

        _ = SaveAfterDelayAsync(pending.Token);
    }

    /// <inheritdoc />
    public string FilePath { get; }

    /// <inheritdoc />
    public AppSettings Current { get; private set; } = new();

    /// <inheritdoc />
    public event EventHandler? Saved;

    /// <inheritdoc />
    public async Task LoadAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            if (!File.Exists(FilePath)) return;
            var stream = File.OpenRead(FilePath);
            await using var streamScope = stream.ConfigureAwait(false); // never resume on the caller's (UI) thread
            Current = await JsonSerializer.DeserializeAsync<AppSettings>(stream, JsonOptions, cancellationToken)
                          .ConfigureAwait(false)
                      ?? new AppSettings();
        }
        catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException)
        {
            // A corrupt settings file must never prevent the app (or a context-menu conversion) from starting.
            Current = new AppSettings();
        }
    }

    /// <inheritdoc />
    public async Task SaveAsync(CancellationToken cancellationToken = default)
    {
        await _saveLock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
            var temporaryPath = FilePath + ".tmp";
            var stream = File.Create(temporaryPath);
            await using (stream.ConfigureAwait(false))
            {
                await JsonSerializer.SerializeAsync(stream, Current, JsonOptions, cancellationToken)
                    .ConfigureAwait(false);
            }

            File.Move(temporaryPath, FilePath, true);
        }
        finally
        {
            _saveLock.Release();
        }

        Saved?.Invoke(this, EventArgs.Empty);
    }

    /// <inheritdoc />
    public Task UpdateAsync(Action<AppSettings> change, CancellationToken cancellationToken = default)
    {
        change(Current);
        return SaveAsync(cancellationToken);
    }

    private async Task SaveAfterDelayAsync(CancellationToken cancellationToken)
    {
        try
        {
            await Task.Delay(SaveDelay, cancellationToken).ConfigureAwait(false);
            await SaveAsync(CancellationToken.None).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            // A newer change re-scheduled the save.
        }
        catch (IOException)
        {
            // The file is briefly locked (e.g. by another FediaMorge process); the next change saves again.
        }
    }
}
