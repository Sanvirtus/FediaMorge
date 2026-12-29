// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Archives.Models;

/// <summary>One coder of a 7z folder: a method (LZMA2, BCJ, …) with its streams and properties.</summary>
/// <param name="MethodId">The method id bytes.</param>
/// <param name="InStreamCount">Packed-side streams it reads.</param>
/// <param name="OutStreamCount">Unpacked-side streams it produces.</param>
/// <param name="Properties">Method properties (for LZMA2 the dictionary size byte).</param>
internal sealed record SevenZipCoder(byte[] MethodId, int InStreamCount, int OutStreamCount, byte[] Properties);
