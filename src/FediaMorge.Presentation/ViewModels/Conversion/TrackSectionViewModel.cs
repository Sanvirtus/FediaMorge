// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Collections.ObjectModel;

namespace FediaMorge.Presentation.ViewModels.Conversion;

/// <summary>"Keep all / keep selected / remove all" plus the track check boxes for one track type.</summary>
public sealed class TrackSectionViewModel : ObservableObject
{
    private int _modeIndex;

    /// <summary>The tracks of this type in the input file.</summary>
    public ObservableCollection<SelectableTrackViewModel> Tracks { get; } = [];

    /// <summary>Index of the selected <see cref="TrackMode" /> (radio buttons are in enum order).</summary>
    public int ModeIndex
    {
        get => _modeIndex;
        set
        {
            if (value >= 0 && SetProperty(ref _modeIndex, value)) OnPropertyChanged(nameof(IsTrackListEnabled));
        }
    }

    /// <summary>The check boxes only matter in "keep selected" mode.</summary>
    public bool IsTrackListEnabled => (TrackMode)ModeIndex == TrackMode.Selected;

    public bool HasTracks => Tracks.Count > 0;

    /// <summary>Replaces the track list.</summary>
    public void SetTracks(IEnumerable<SelectableTrackViewModel> tracks)
    {
        Tracks.Clear();
        foreach (var track in tracks) Tracks.Add(track);
        ModeIndex = (int)TrackMode.All;
        OnPropertyChanged(nameof(HasTracks));
    }

    /// <summary>The user's choice as a <see cref="TrackSelection" />.</summary>
    public TrackSelection ToSelection()
    {
        return (TrackMode)ModeIndex switch
        {
            TrackMode.All => TrackSelection.All,
            TrackMode.None => TrackSelection.None,
            _ => TrackSelection.Only(Tracks.Where(track => track.IsSelected).Select(track => track.Id).ToArray())
        };
    }
}
