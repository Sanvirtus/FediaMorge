// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.App.Helpers;

/// <summary>
///     Author and license details shown in Settings → About.
/// </summary>
public static class ProductInfo
{
    /// <summary>The product name as users see it.</summary>
    public const string DisplayName = "Fedia Morge";

    /// <summary>The original author.</summary>
    public const string AuthorName = "Sanvirtus";

    /// <summary>"0.1.0", as set in Directory.Build.props.</summary>
    public static string Version { get; } = typeof(ProductInfo).Assembly.GetName().Version?.ToString(3) ?? string.Empty;

    /// <summary>The author's GitHub profile.</summary>
    public static Uri AuthorProfile { get; } = new("https://github.com/Sanvirtus");

    /// <summary>Where the complete source code is published.</summary>
    public static Uri SourceRepository { get; } = new("https://github.com/Sanvirtus/FediaMorge");

    /// <summary>The license text in the repository.</summary>
    public static Uri LicenseText { get; } = new("https://github.com/Sanvirtus/FediaMorge/blob/main/LICENSE");

    /// <summary>The license texts of the Microsoft components that are bundled with the app.</summary>
    public static string ThirdPartyLicensesDirectory { get; } = Path.Combine(AppContext.BaseDirectory, "Licenses");
}
