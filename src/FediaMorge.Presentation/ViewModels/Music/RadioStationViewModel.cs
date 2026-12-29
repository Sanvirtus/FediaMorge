// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Presentation.ViewModels.Music;

/// <summary>One saved radio station in the station list.</summary>
public sealed class RadioStationViewModel(RadioStation station) : ObservableObject
{
    private const string StationGlyph = ""; // antenna / radio
    private const string PlayingGlyph = ""; // play
    private bool _isCurrent;

    private RadioStation _station = station;

    /// <summary>The station (replaced after editing).</summary>
    public RadioStation Station
    {
        get => _station;
        set
        {
            if (!SetProperty(ref _station, value)) return;
            OnPropertyChanged(nameof(Name));
            OnPropertyChanged(nameof(Details));
        }
    }

    /// <summary>True while this station is playing.</summary>
    public bool IsCurrent
    {
        get => _isCurrent;
        set
        {
            if (SetProperty(ref _isCurrent, value)) OnPropertyChanged(nameof(Glyph));
        }
    }

    public string Name => Station.Name;

    /// <summary>"Genre · description", or the stream address when neither is set.</summary>
    public string Details
    {
        get
        {
            var parts = new[] { Station.Genre, Station.Description }.Where(part => !string.IsNullOrWhiteSpace(part))
                .ToList();
            return parts.Count > 0 ? string.Join(" · ", parts) : Station.StreamAddress;
        }
    }

    public string Glyph => IsCurrent ? PlayingGlyph : StationGlyph;
}
