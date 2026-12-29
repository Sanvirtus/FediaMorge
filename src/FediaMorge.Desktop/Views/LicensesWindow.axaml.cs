// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using Avalonia.Controls;
using Avalonia.Platform;

namespace FediaMorge.Desktop.Views;

/// <summary>The license texts of the components inside the program.</summary>
public sealed partial class LicensesWindow : Window
{
    private static readonly Uri LicenseAddress = new("avares://FediaMorge/Assets/ThirdPartyLicenses.txt");

    /// <summary>Creates the window.</summary>
    public LicensesWindow()
    {
        InitializeComponent();
        using var reader = new StreamReader(AssetLoader.Open(LicenseAddress));
        LicenseText.Text = reader.ReadToEnd();
    }
}
