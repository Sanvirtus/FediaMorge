// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Archives.Models;

/// <summary>
///     Connects a coder's input (<paramref name="InIndex" />) to another coder's output (<paramref name="OutIndex" />
///     ) inside a 7z folder.
/// </summary>
/// <param name="InIndex">Folder-wide index of the input stream.</param>
/// <param name="OutIndex">Folder-wide index of the output stream that feeds it.</param>
internal readonly record struct SevenZipBindPair(int InIndex, int OutIndex);
