// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Presentation.ViewModels.Conversion;

/// <summary>A track with a check box in the conversion window.</summary>
public sealed class SelectableTrackViewModel(int id, string label) : ObservableObject
{
    private bool _isSelected = true;

    /// <summary>Track id used in <see cref="TrackSelection" />.</summary>
    public int Id { get; } = id;

    /// <summary>Description shown next to the check box.</summary>
    public string Label { get; } = label;

    public bool IsSelected
    {
        get => _isSelected;
        set => SetProperty(ref _isSelected, value);
    }
}
