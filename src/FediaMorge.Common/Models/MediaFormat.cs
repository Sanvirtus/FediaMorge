// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Common.Models;

/// <summary>A conversion target format.</summary>
/// <param name="Id">Stable identifier used on the command line and in settings (e.g. "webp").</param>
/// <param name="DisplayName">Human readable name shown in menus.</param>
/// <param name="Extension">File extension including the leading dot.</param>
/// <param name="Kind">Whether this is an image or video format.</param>
/// <param name="DefaultInContextMenu">Whether the format is listed in the Explorer menu by default.</param>
public sealed record MediaFormat(
    string Id,
    string DisplayName,
    string Extension,
    MediaKind Kind,
    bool DefaultInContextMenu)
{
    /// <inheritdoc />
    public override string ToString()
    {
        return DisplayName;
    }
}
