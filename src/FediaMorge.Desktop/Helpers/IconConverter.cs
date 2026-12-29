// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data.Converters;

namespace FediaMorge.Desktop.Helpers;

/// <summary>Finds the icon "Icon.&lt;value&gt;" in the resources, e.g. for an <see cref="ArchiveItemKind" />.</summary>
public sealed class IconConverter : IValueConverter
{
    /// <summary>The shared instance.</summary>
    public static IconConverter Instance { get; } = new();

    /// <inheritdoc />
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return Application.Current?.FindResource($"Icon.{value}");
    }

    /// <inheritdoc />
    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
