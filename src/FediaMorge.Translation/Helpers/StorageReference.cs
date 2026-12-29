// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Translation.Helpers;

/// <summary>Reference to a tensor storage inside a PyTorch checkpoint.</summary>
/// <param name="Key">Storage key (file name inside the archive, or position in the legacy stream).</param>
/// <param name="DataType">"float", "half" or "bfloat16".</param>
internal sealed record StorageReference(string Key, string DataType);
