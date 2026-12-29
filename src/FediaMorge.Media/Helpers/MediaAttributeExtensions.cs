// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Media.Interfaces.Interop;

namespace FediaMorge.Media.Helpers;

/// <summary>Convenience accessors for <see cref="IMFAttributes" />.</summary>
internal static class MediaAttributeExtensions
{
    private const int HighHalfShift = 32;
    private const long LowHalfMask = 0xFFFFFFFF;

    /// <summary>Reads a 32-bit value, or <paramref name="fallback" /> when the attribute is missing.</summary>
    public static int GetUInt32OrDefault(this IMFAttributes attributes, Guid key, int fallback = 0)
    {
        return attributes.GetUINT32(key, out var value) >= 0 ? value : fallback;
    }

    /// <summary>Reads a GUID value, or <see cref="Guid.Empty" /> when missing.</summary>
    public static Guid GetGuidOrDefault(this IMFAttributes attributes, Guid key)
    {
        return attributes.GetGUID(key, out var value) >= 0 ? value : Guid.Empty;
    }

    /// <summary>
    ///     Reads a packed pair such as frame size (width, height) or frame rate (numerator, denominator):
    ///     the first value lives in the high 32 bits, the second in the low 32 bits.
    /// </summary>
    public static (int First, int Second) GetPair(this IMFAttributes attributes, Guid key)
    {
        if (attributes.GetUINT64(key, out var packed) < 0) return (0, 0);
        return ((int)(packed >> HighHalfShift), (int)(packed & LowHalfMask));
    }

    /// <summary>Writes a packed pair (see <see cref="GetPair" />).</summary>
    public static void SetPair(this IMFAttributes attributes, Guid key, int first, int second)
    {
        var packed = ((long)first << HighHalfShift) | (uint)second;
        MediaFoundationRuntime.Check(attributes.SetUINT64(key, packed), "Set attribute pair");
    }

    /// <summary>Writes a 32-bit value, throwing on failure.</summary>
    public static void SetUInt32(this IMFAttributes attributes, Guid key, int value)
    {
        MediaFoundationRuntime.Check(attributes.SetUINT32(key, value), "Set attribute");
    }
}
