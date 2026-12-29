// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Translation.Helpers;

/// <summary>A tensor as described by <c>torch._utils._rebuild_tensor_v2</c>: storage, offset, shape and strides.</summary>
/// <param name="Storage">Backing storage.</param>
/// <param name="Offset">Element offset into the storage.</param>
/// <param name="Shape">Dimensions.</param>
/// <param name="Strides">Element strides per dimension.</param>
internal sealed record TensorReference(StorageReference Storage, int Offset, int[] Shape, int[] Strides);
