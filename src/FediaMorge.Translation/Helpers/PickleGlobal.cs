// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Translation.Helpers;

/// <summary>A reference to a Python global (module + name) found in a pickle. It is never executed.</summary>
/// <param name="Module">Python module, e.g. "collections".</param>
/// <param name="Name">Attribute name, e.g. "OrderedDict".</param>
internal sealed record PickleGlobal(string Module, string Name);
