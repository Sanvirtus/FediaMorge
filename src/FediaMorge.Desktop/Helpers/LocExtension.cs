// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Common.Services;

namespace FediaMorge.Desktop.Helpers;

/// <summary>Localized text in XAML: <c>{helpers:Loc Main_Open}</c>. The views are rebuilt when the language changes.</summary>
public sealed class LocExtension(string key)
{
    /// <summary>Returns the text.</summary>
    public object ProvideValue()
    {
        return LocalizationService.Instance.Get(key);
    }
}
