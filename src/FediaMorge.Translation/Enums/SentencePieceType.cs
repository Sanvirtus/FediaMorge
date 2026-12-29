// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Translation.Enums;

/// <summary>Piece types stored in a SentencePiece model (sentencepiece_model.proto).</summary>
internal enum SentencePieceType
{
    /// <summary>A regular vocabulary piece.</summary>
    Normal = 1,

    /// <summary>The unknown-token placeholder.</summary>
    Unknown = 2,

    /// <summary>Control symbols such as &lt;s&gt; and &lt;/s&gt;.</summary>
    Control = 3,

    /// <summary>Pieces that must always be matched as a whole.</summary>
    UserDefined = 4,

    /// <summary>Reserved, unused pieces.</summary>
    Unused = 5,

    /// <summary>Byte-fallback pieces.</summary>
    Byte = 6
}
