// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using Windows.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;

namespace FediaMorge.App.Helpers.Skins;

/// <summary>
///     Control templates do not use the accent brushes directly but aliases such as <c>AccentButtonBackground</c> or
///     <c>SliderThumbBackground</c>. Those aliases are resolved inside the Windows control resources, so overriding the
///     accent brushes alone leaves buttons, sliders and switches in the Windows accent. This class overrides the aliases.
/// </summary>
public static class SkinAccentAliases
{
    private const double PointerOverOpacity = 0.9;
    private const double PressedOpacity = 0.8;

    /// <summary>Aliases painted with the plain accent.</summary>
    private static readonly string[] RestKeys =
    [
        "AccentButtonBackground", "AccentButtonBorderBrush", "SliderThumbBackground", "SliderTrackValueFill",
        "ToggleSwitchFillOn", "ToggleButtonBackgroundChecked", "CheckBoxCheckBackgroundFillChecked",
        "CheckBoxCheckBackgroundStrokeChecked", "RadioButtonOuterEllipseCheckedFill",
        "RadioButtonOuterEllipseCheckedStroke",
        "ProgressBarForeground", "ProgressRingForegroundThemeBrush", "PivotHeaderItemSelectedPipeFill",
        "ListViewItemSelectionIndicatorBrush", "GridViewItemSelectionIndicatorBrush",
        "NavigationViewSelectionIndicatorForeground",
        "SelectorBarSelectedPillBackground", "ComboBoxItemPillFillBrush"
    ];

    /// <summary>Aliases for the hovered state.</summary>
    private static readonly string[] PointerOverKeys =
    [
        "AccentButtonBackgroundPointerOver", "AccentButtonBorderBrushPointerOver", "SliderThumbBackgroundPointerOver",
        "SliderTrackValueFillPointerOver", "ToggleSwitchFillOnPointerOver", "ToggleButtonBackgroundCheckedPointerOver",
        "CheckBoxCheckBackgroundFillCheckedPointerOver", "CheckBoxCheckBackgroundStrokeCheckedPointerOver",
        "RadioButtonOuterEllipseCheckedFillPointerOver", "RadioButtonOuterEllipseCheckedStrokePointerOver",
        "ListViewItemSelectionIndicatorPointerOverBrush", "GridViewItemSelectionIndicatorPointerOverBrush"
    ];

    /// <summary>Aliases for the pressed state.</summary>
    private static readonly string[] PressedKeys =
    [
        "AccentButtonBackgroundPressed", "AccentButtonBorderBrushPressed", "SliderThumbBackgroundPressed",
        "SliderTrackValueFillPressed", "ToggleSwitchFillOnPressed", "ToggleButtonBackgroundCheckedPressed",
        "CheckBoxCheckBackgroundFillCheckedPressed", "CheckBoxCheckBackgroundStrokeCheckedPressed",
        "RadioButtonOuterEllipseCheckedFillPressed", "RadioButtonOuterEllipseCheckedStrokePressed",
        "ListViewItemSelectionIndicatorPressedBrush", "GridViewItemSelectionIndicatorPressedBrush"
    ];

    /// <summary>Text and glyphs drawn on top of the accent.</summary>
    private static readonly string[] OnAccentKeys =
    [
        "AccentButtonForeground", "AccentButtonForegroundPointerOver", "AccentButtonForegroundPressed",
        "ToggleButtonForegroundChecked", "ToggleButtonForegroundCheckedPointerOver",
        "ToggleButtonForegroundCheckedPressed",
        "CheckBoxCheckGlyphForegroundChecked", "CheckBoxCheckGlyphForegroundCheckedPointerOver",
        "CheckBoxCheckGlyphForegroundCheckedPressed", "ToggleSwitchKnobFillOn", "ToggleSwitchKnobFillOnPointerOver",
        "ToggleSwitchKnobFillOnPressed", "RadioButtonCheckGlyphFill", "RadioButtonCheckGlyphFillPointerOver",
        "RadioButtonCheckGlyphFillPressed"
    ];

    /// <summary>Adds the aliases for <paramref name="accent" /> (and the color drawn on it) to a theme dictionary.</summary>
    public static void Add(ResourceDictionary theme, Color accent, Color? onAccent)
    {
        Fill(theme, RestKeys, new SolidColorBrush(accent));
        Fill(theme, PointerOverKeys, new SolidColorBrush(SkinColorMath.WithOpacity(accent, PointerOverOpacity)));
        Fill(theme, PressedKeys, new SolidColorBrush(SkinColorMath.WithOpacity(accent, PressedOpacity)));
        if (onAccent is { } foreground) Fill(theme, OnAccentKeys, new SolidColorBrush(foreground));
    }

    private static void Fill(ResourceDictionary theme, string[] keys, Brush brush)
    {
        foreach (var key in keys) theme[key] = brush;
    }
}
