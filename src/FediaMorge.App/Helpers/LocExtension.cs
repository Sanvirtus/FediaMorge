// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Common.Services;
using Microsoft.UI.Xaml.Markup;

namespace FediaMorge.App.Helpers;

/// <summary>
///     XAML markup extension for localized text: <c>Text="{helpers:Loc Key=Main_Open}"</c>.
///     Views are rebuilt when the language changes, so a one-time lookup is sufficient.
/// </summary>
[MarkupExtensionReturnType(ReturnType = typeof(string))]
public sealed partial class LocExtension : MarkupExtension
{
    /// <summary>Resource key in Strings.resx.</summary>
    public string Key { get; set; } = string.Empty;

    /// <inheritdoc />
    protected override object ProvideValue()
    {
        return LocalizationService.Instance.Get(Key);
    }
}
