// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Runtime.InteropServices;
using FediaMorge.Media.Interfaces.Interop;

namespace FediaMorge.Media.Helpers;

/// <summary>Process-wide Media Foundation startup plus small helpers for HRESULTs and COM lifetime.</summary>
internal static class MediaFoundationRuntime
{
    private const int DefaultAttributeCapacity = 4;

    private static readonly Lazy<bool> Started = new(() =>
    {
        Check(MediaFoundationNative.MFStartup(MediaFoundationConstants.Version, MediaFoundationConstants.StartupLite),
            "Media Foundation could not be started");
        return true;
    });

    /// <summary>Starts Media Foundation once per process (it shuts down with the process).</summary>
    public static void EnsureStarted()
    {
        _ = Started.Value;
    }

    /// <summary>Throws a <see cref="COMException" /> when <paramref name="hresult" /> indicates failure.</summary>
    public static void Check(int hresult, string operation)
    {
        if (hresult < 0) throw new COMException($"{operation} (0x{hresult:X8}).", hresult);
    }

    /// <summary>Releases a COM object right away instead of waiting for the garbage collector.</summary>
    /// <remarks>Prompt release matters: Media Foundation recycles samples from small pools and stalls otherwise.</remarks>
    public static void Release(object? comObject)
    {
        if (comObject is not null && Marshal.IsComObject(comObject)) Marshal.ReleaseComObject(comObject);
    }

    /// <summary>Creates an empty attribute store.</summary>
    public static IMFAttributes CreateAttributes()
    {
        Check(MediaFoundationNative.MFCreateAttributes(out var attributes, DefaultAttributeCapacity),
            "MFCreateAttributes failed");
        return attributes;
    }

    /// <summary>Creates a media type with the given major type and subtype.</summary>
    public static IMFMediaType CreateMediaType(Guid majorType, Guid subtype)
    {
        Check(MediaFoundationNative.MFCreateMediaType(out var mediaType), "MFCreateMediaType failed");
        Check(mediaType.SetGUID(MediaFoundationGuids.MajorType, majorType), "Set major type");
        Check(mediaType.SetGUID(MediaFoundationGuids.Subtype, subtype), "Set subtype");
        return mediaType;
    }
}
