// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.App.Helpers.Chrome;

/// <summary>Win32 SUBCLASSPROC: receives the messages of a subclassed window before its own window procedure.</summary>
public delegate nint WindowSubclassProcedure(nint windowHandle, uint message, nint wordParameter, nint longParameter,
    nuint subclassId, nuint referenceData);
