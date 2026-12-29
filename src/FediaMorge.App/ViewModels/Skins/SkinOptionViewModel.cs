// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using Windows.UI;
using FediaMorge.App.Helpers.Skins;
using FediaMorge.Common.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;

namespace FediaMorge.App.ViewModels.Skins;

/// <summary>One card of the skin gallery: a small painted preview, the name and who made it.</summary>
public sealed class SkinOptionViewModel(SkinDefinition skin) : ObservableObject
{
    private static readonly Color DarkSurface = Color.FromArgb(0xB0, 0x30, 0x30, 0x38);
    private static readonly Color LightSurface = Color.FromArgb(0xD0, 0xFF, 0xFF, 0xFF);

    private bool _isSelected;

    public SkinDefinition Skin { get; } = skin;

    public string Name => Skin.Name;

    /// <summary>"by Sanvirtus · built-in".</summary>
    public string Details
    {
        get
        {
            var localization = LocalizationService.Instance;
            var author = string.IsNullOrWhiteSpace(Skin.Author) ? null : localization.Format("Skins_By", Skin.Author);
            var origin = Skin.IsBuiltIn ? localization.Get("Skins_BuiltIn") : null;
            return string.Join(" · ", new[] { author, origin }.Where(part => part is not null));
        }
    }

    public string Description => Skin.Description ?? string.Empty;

    /// <summary>The skin's background, for the preview.</summary>
    public Brush PreviewBackground { get; } = SkinBrushes.CreateBackground(skin.Background);

    /// <summary>The skin's accent, for the preview's buttons.</summary>
    public Brush PreviewAccent { get; } = new SolidColorBrush(SkinBrushes.AccentColor(skin));

    /// <summary>The skin's card color, for the preview's panel.</summary>
    public Brush PreviewSurface { get; } = SkinBrushes.Solid(skin.Colors.Surface,
        skin.BaseTheme == AppTheme.Light ? LightSurface : DarkSurface);

    /// <summary>The preview's panel uses the skin's corner radius.</summary>
    public CornerRadius PreviewCornerRadius { get; } = new(Math.Min(skin.Shape.CornerRadius, 12));

    /// <summary>True for the active skin (highlighted in the gallery).</summary>
    public bool IsSelected
    {
        get => _isSelected;
        set => SetProperty(ref _isSelected, value);
    }
}
