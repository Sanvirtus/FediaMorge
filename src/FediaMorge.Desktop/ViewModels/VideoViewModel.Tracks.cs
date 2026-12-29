// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Collections.ObjectModel;
using FediaMorge.Subtitles.Helpers;
using FediaMorge.Subtitles.Models;

namespace FediaMorge.Desktop.ViewModels;

/// <summary>Audio tracks and subtitles, with their translation.</summary>
public sealed partial class VideoViewModel
{
    private const int NoSubtitles = -1;
    private IReadOnlyList<SubtitleCue> _cues = [];
    private int _cuesRequest;
    private ChoiceOption<int>? _selectedAudioTrack;
    private ChoiceOption<int>? _selectedSubtitles;
    private string? _subtitleText;

    /// <summary>Translates the subtitles while the video plays.</summary>
    public SubtitleTranslationViewModel Translation { get; }

    public ObservableCollection<ChoiceOption<int>> AudioTracks { get; } = [];

    public bool HasSeveralAudioTracks => AudioTracks.Count > 1;

    /// <summary>"Off" and the subtitles that were found.</summary>
    public ObservableCollection<ChoiceOption<int>> SubtitleTracks { get; } = [];

    public bool HasSubtitles => SubtitleTracks.Count > 1;

    /// <summary>The audio track that plays, or null for a video without sound.</summary>
    public ChoiceOption<int>? SelectedAudioTrack
    {
        get => _selectedAudioTrack;
        set
        {
            if (value is not null && SetProperty(ref _selectedAudioTrack, value)) Restart();
        }
    }

    /// <summary>The subtitles that show.</summary>
    public ChoiceOption<int>? SelectedSubtitles
    {
        get => _selectedSubtitles;
        set
        {
            if (value is null || !SetProperty(ref _selectedSubtitles, value)) return;
            if (value.Value != NoSubtitles) Translation.SelectedSourceIndex = value.Value;
            _services.ReportFailure(LoadCuesAsync(value.Value));
        }
    }

    /// <summary>What to read right now: the translation while there is one, else the original.</summary>
    public string? SubtitleText
    {
        get => _subtitleText;
        private set
        {
            if (SetProperty(ref _subtitleText, value)) OnPropertyChanged(nameof(HasSubtitleText));
        }
    }

    public bool HasSubtitleText => !string.IsNullOrWhiteSpace(SubtitleText);

    private void ShowTracks()
    {
        AudioTracks.Clear();
        foreach (var track in _media!.Audio) AudioTracks.Add(new ChoiceOption<int>(track.Id, track.Describe()));
        _selectedAudioTrack = AudioTracks.FirstOrDefault();
        OnPropertyChanged(nameof(SelectedAudioTrack));
        OnPropertyChanged(nameof(HasSeveralAudioTracks));
    }

    private async Task LoadSubtitlesAsync(int request)
    {
        await Translation.LoadSourcesAsync(_media!.Path);
        if (request != _request) return; // closed meanwhile
        SubtitleTracks.Clear();
        SubtitleTracks.Add(new ChoiceOption<int>(NoSubtitles, _services.Localization.Get("Player_SubtitlesOff")));
        for (var index = 0; index < Translation.SourceTracks.Count; index++)
            SubtitleTracks.Add(new ChoiceOption<int>(index, Translation.SourceTracks[index].Label));
        OnPropertyChanged(nameof(HasSubtitles));
        SelectedSubtitles = SubtitleTracks[Translation.SelectedSourceIndex + 1];
    }

    private async Task LoadCuesAsync(int index)
    {
        var request = ++_cuesRequest;
        _cues = [];
        if (index == NoSubtitles || _media is null || Translation.SourceTracks[index].Value is not { } track) return;
        var cues = await _services.Subtitles.LoadAsync(_media.Path, track);
        if (request == _cuesRequest) _cues = cues;
    }

    private void ShowSubtitlesAt(TimeSpan time)
    {
        Translation.OnPlaybackPosition(time);
        SubtitleText = Translation.IsActive
            ? Translation.OverlayText
            : string.Join(Environment.NewLine, SubtitleCueList.ActiveIndices(_cues, time)
                .Select(index => SubtitleTextProcessor.StripFormatting(_cues[index].Text)));
    }

    private void CloseSubtitles()
    {
        _cuesRequest++;
        _cues = [];
        _selectedSubtitles = null;
        SubtitleText = null;
        SubtitleTracks.Clear();
        Translation.Reset();
        OnPropertyChanged(nameof(HasSubtitles));
    }
}
