// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.App.ViewModels.Settings;

/// <summary>A format check box in the Explorer-menu settings.</summary>
public sealed class FormatToggleViewModel(MediaFormat format, bool isEnabled, Action changed) : ObservableObject
{
    private bool _isEnabled = isEnabled;

    public MediaFormat Format { get; } = format;

    public string Label => Format.DisplayName;

    /// <summary>Whether the format appears in the "Convert to" submenu.</summary>
    public bool IsEnabled
    {
        get => _isEnabled;
        set
        {
            if (SetProperty(ref _isEnabled, value)) changed();
        }
    }
}
