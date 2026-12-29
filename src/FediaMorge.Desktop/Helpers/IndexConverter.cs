// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Globalization;
using Avalonia.Data;
using Avalonia.Data.Converters;

namespace FediaMorge.Desktop.Helpers;

/// <summary>Checks the radio button whose number, given as the parameter, is the chosen index.</summary>
public sealed class IndexConverter : IValueConverter
{
    /// <summary>The shared instance.</summary>
    public static IndexConverter Instance { get; } = new();

    /// <inheritdoc />
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value is int index && index == Number(parameter);
    }

    /// <summary>The button that is unchecked at the same time changes nothing.</summary>
    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value is true ? Number(parameter) : BindingOperations.DoNothing;
    }

    private static int Number(object? parameter)
    {
        return System.Convert.ToInt32(parameter, CultureInfo.InvariantCulture);
    }
}
