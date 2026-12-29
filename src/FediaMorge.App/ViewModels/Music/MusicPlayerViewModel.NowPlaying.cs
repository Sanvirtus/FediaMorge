// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Runtime.InteropServices;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Media;
using Windows.Media.Playback;
using Windows.Storage.Streams;
using FediaMorge.App.Helpers.Diagnostics;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;

namespace FediaMorge.App.ViewModels.Music;

/// <summary>"Now playing": title, artist, album, cover art, the song on air for radio, and the Windows media flyout.</summary>
public sealed partial class MusicPlayerViewModel
{
    private ImageSource? _coverImage;
    private CancellationTokenSource? _metadataWatch;
    private string? _nowPlayingArtist;
    private string? _nowPlayingDetails;
    private string _nowPlayingTitle = string.Empty;
    private string? _onAirText;
    private string? _stationGenre;

    public string NowPlayingTitle
    {
        get => _nowPlayingTitle;
        private set
        {
            if (SetProperty(ref _nowPlayingTitle, value)) NowPlayingChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    public string? NowPlayingArtist
    {
        get => _nowPlayingArtist;
        private set
        {
            if (SetProperty(ref _nowPlayingArtist, value)) NowPlayingChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    /// <summary>"Album · 2021" for files, "Genre · 128 kbit/s" for radio.</summary>
    public string? NowPlayingDetails
    {
        get => _nowPlayingDetails;
        private set => SetProperty(ref _nowPlayingDetails, value);
    }

    /// <summary>The song a radio station announces ("Artist - Title"), or null.</summary>
    public string? OnAirText
    {
        get => _onAirText;
        private set => SetProperty(ref _onAirText, value);
    }

    /// <summary>"Artist – Title" for the tray tooltip.</summary>
    public string NowPlayingSummary =>
        string.IsNullOrWhiteSpace(NowPlayingArtist) ? NowPlayingTitle : $"{NowPlayingArtist} – {NowPlayingTitle}";

    /// <summary>Raised when the title or artist changes (the tray icon tooltip follows it).</summary>
    public event EventHandler? NowPlayingChanged;

    private void ShowNowPlaying(PlaylistEntry entry)
    {
        NowPlayingTitle = entry.DisplayTitle;
        NowPlayingArtist = entry.Artist;
        _stationGenre = entry.Kind == PlaylistEntryKind.Stream ? entry.Genre : null;
        NowPlayingDetails = JoinDetails(entry.Album, _stationGenre);
        OnAirText = null;
        CoverImage = null;
    }

    /// <summary>Reads the tags of the playing file for the cover, album and year, and updates the media flyout.</summary>
    private async Task LoadFileDetailsAsync(PlaylistEntry entry, MediaPlaybackItem item, int generation)
    {
        var tags = await _services.AudioTags.ReadAsync(entry.Location);
        if (generation != _playbackGeneration) return;

        NowPlayingTitle = string.IsNullOrWhiteSpace(tags.Title) ? entry.DisplayTitle : tags.Title;
        NowPlayingArtist = tags.Artist ?? entry.Artist;
        NowPlayingDetails = JoinDetails(tags.Album ?? entry.Album, tags.Year);
        CoverImage = tags.CoverArt is null ? null : await CreateImageAsync(tags.CoverArt);
        await ApplySystemDisplayAsync(item, tags.CoverArt);
    }

    /// <summary>Follows the station's "now playing" announcements until another track starts.</summary>
    private void StartMetadataWatch(Uri streamAddress, MediaPlaybackItem item)
    {
        ApplySystemDisplayAsync(item, null).ReportFailure();
        var watch = new CancellationTokenSource();
        _metadataWatch = watch;
        var progress = new Progress<StreamMetadata>(metadata =>
        {
            if (watch.IsCancellationRequested) return;
            AdoptStationName(metadata);
            OnAirText = metadata.NowPlaying;
            var bitrate = metadata.BitrateKilobits is { } kilobits
                ? _services.Localization.Format("Music_Bitrate", kilobits)
                : null;
            NowPlayingDetails = JoinDetails(_stationGenre ?? metadata.Genre, bitrate);
            if (metadata.NowPlaying is not null) ApplySystemDisplayAsync(item, null).ReportFailure();
        });
        WatchMetadataAsync(streamAddress, progress, watch.Token).ReportFailure();
    }

    /// <summary>A stream added without a title takes the name the station announces (in the player and the playlist).</summary>
    private void AdoptStationName(StreamMetadata metadata)
    {
        if (string.IsNullOrWhiteSpace(metadata.StationName)) return;
        var track = _currentTrack;
        if (track is null || track.Entry.Title is not null) return;

        track.Entry = track.Entry with { Title = metadata.StationName, Genre = track.Entry.Genre ?? metadata.Genre };
        SyncEntriesFromTracks();
        NowPlayingTitle = metadata.StationName;
    }

    private async Task WatchMetadataAsync(Uri streamAddress, IProgress<StreamMetadata> progress,
        CancellationToken cancellationToken)
    {
        try
        {
            await _services.StreamMetadata.WatchAsync(streamAddress, progress, cancellationToken);
        }
        catch (Exception exception) when
            (exception is HttpRequestException or IOException or OperationCanceledException)
        {
            // Titles are a bonus: the station keeps playing without them.
        }
    }

    private void StopMetadataWatch()
    {
        _metadataWatch?.Cancel();
        _metadataWatch?.Dispose();
        _metadataWatch = null;
    }

    /// <summary>Title, artist and cover in the Windows media flyout (shown by the volume and media keys).</summary>
    private async Task ApplySystemDisplayAsync(MediaPlaybackItem item, byte[]? coverArt)
    {
        var properties = item.GetDisplayProperties();
        properties.Type = MediaPlaybackType.Music;
        properties.MusicProperties.Title = OnAirText ?? NowPlayingTitle;
        properties.MusicProperties.Artist = OnAirText is null ? NowPlayingArtist ?? string.Empty : NowPlayingTitle;
        if (coverArt is not null)
        {
            var stream = new InMemoryRandomAccessStream();
            await stream.WriteAsync(coverArt.AsBuffer());
            stream.Seek(0);
            properties.Thumbnail = RandomAccessStreamReference.CreateFromStream(stream);
        }

        item.ApplyDisplayProperties(properties);
    }

    private static async Task<ImageSource?> CreateImageAsync(byte[] imageBytes)
    {
        try
        {
            using var stream = new InMemoryRandomAccessStream();
            await stream.WriteAsync(imageBytes.AsBuffer());
            stream.Seek(0);
            var image = new BitmapImage();
            await image.SetSourceAsync(stream);
            return image;
        }
        catch (Exception exception) when (exception is ArgumentException or COMException)
        {
            return null; // an unreadable picture simply shows the placeholder
        }
    }

    private static string? JoinDetails(params string?[] parts)
    {
        var present = parts.Where(part => !string.IsNullOrWhiteSpace(part)).Distinct().ToList();
        return present.Count == 0 ? null : string.Join(" · ", present);
    }
}
