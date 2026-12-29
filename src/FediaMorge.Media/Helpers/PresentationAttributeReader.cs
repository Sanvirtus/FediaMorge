// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Runtime.InteropServices;
using FediaMorge.Media.Interfaces.Interop;

namespace FediaMorge.Media.Helpers;

/// <summary>Reads PROPVARIANT-valued presentation attributes (duration, stream language, stream name).</summary>
internal static class PresentationAttributeReader
{
    // PROPVARIANT is 24 bytes on 64-bit Windows: a 2-byte variant type, padding, then the value at offset 8.
    private const int PropertyVariantSize = 24;
    private const int ValueOffset = 8;
    private const short VariantTypeUnsigned64 = 21; // VT_UI8
    private const short VariantTypeWideString = 31; // VT_LPWSTR

    /// <summary>Reads an unsigned 64-bit attribute (e.g. duration in 100-ns units).</summary>
    public static long? ReadInt64(IMFSourceReader reader, int streamIndex, Guid key)
    {
        return Read(reader, streamIndex, key) as long?;
    }

    /// <summary>Reads a string attribute (e.g. RFC 1766 language tag).</summary>
    public static string? ReadString(IMFSourceReader reader, int streamIndex, Guid key)
    {
        return Read(reader, streamIndex, key) as string;
    }

    private static object? Read(IMFSourceReader reader, int streamIndex, Guid key)
    {
        var propertyVariant = Marshal.AllocCoTaskMem(PropertyVariantSize);
        try
        {
            ClearMemory(propertyVariant);
            if (reader.GetPresentationAttribute(streamIndex, key, propertyVariant) < 0) return null;
            return Marshal.ReadInt16(propertyVariant) switch
            {
                VariantTypeUnsigned64 => Marshal.ReadInt64(propertyVariant, ValueOffset),
                VariantTypeWideString => Marshal.PtrToStringUni(Marshal.ReadIntPtr(propertyVariant, ValueOffset)),
                _ => null
            };
        }
        finally
        {
            MediaFoundationNative.PropVariantClear(propertyVariant);
            Marshal.FreeCoTaskMem(propertyVariant);
        }
    }

    private static unsafe void ClearMemory(IntPtr memory)
    {
        new Span<byte>((void*)memory, PropertyVariantSize).Clear();
    }
}
