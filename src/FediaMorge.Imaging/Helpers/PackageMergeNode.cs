// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Imaging.Helpers;

/// <summary>An item of the package-merge algorithm: a leaf (symbol ≥ 0) or a package of two items.</summary>
/// <param name="Weight">Combined symbol frequency.</param>
/// <param name="Symbol">Symbol for leaves, -1 for packages.</param>
/// <param name="Left">First packaged item.</param>
/// <param name="Right">Second packaged item.</param>
internal sealed record PackageMergeNode(long Weight, int Symbol, PackageMergeNode? Left, PackageMergeNode? Right);
