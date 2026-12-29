// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.App.Enums;

/// <summary>Zoom requests sent from the image viewer's view model to its view.</summary>
public enum ZoomAction
{
    /// <summary>Zoom in one step around the center.</summary>
    In,

    /// <summary>Zoom out one step around the center.</summary>
    Out,

    /// <summary>Fit the whole image into the window.</summary>
    Fit,

    /// <summary>Show the image at 100 % (one image pixel per screen pixel).</summary>
    ActualSize
}
