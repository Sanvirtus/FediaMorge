// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Archives.Enums;

/// <summary>What unpacking does with a file whose name is already taken in the destination folder.</summary>
public enum ExistingFileAction
{
    /// <summary>Unpack next to it under a free name: "photo (2).jpg".</summary>
    KeepBoth,

    /// <summary>Replace the file on disk with the one from the archive.</summary>
    Replace,

    /// <summary>Leave the file on disk alone and do not unpack this one.</summary>
    Skip
}
