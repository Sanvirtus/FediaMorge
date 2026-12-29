// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using Avalonia.Media;

namespace FediaMorge.Desktop.Helpers.Particles;

/// <summary>One shape of a particle; most particles have a single one.</summary>
internal sealed record ParticlePart(Geometry Geometry, IBrush Fill, IPen? Outline = null);
