// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Runtime.InteropServices;
using FediaMorge.Media.Interfaces.Interop;

namespace FediaMorge.Media.Helpers;

/// <summary>Opens source readers and lists their streams.</summary>
internal static class SourceReaderFactory
{
    /// <summary>Opens <paramref name="path" /> for reading.</summary>
    /// <param name="path">Media file.</param>
    /// <param name="useHardware">Allow GPU decoders.</param>
    /// <param name="enableVideoProcessing">Let the reader convert color formats, deinterlace and resize.</param>
    public static IMFSourceReader Open(string path, bool useHardware, bool enableVideoProcessing = true)
    {
        MediaFoundationRuntime.EnsureStarted();
        var attributes = MediaFoundationRuntime.CreateAttributes();
        try
        {
            if (enableVideoProcessing) attributes.SetUInt32(MediaFoundationGuids.EnableAdvancedVideoProcessing, 1);
            attributes.SetUInt32(MediaFoundationGuids.EnableHardwareTransforms, useHardware ? 1 : 0);

            var hresult = MediaFoundationNative.MFCreateSourceReaderFromURL(path, attributes, out var reader);
            if (hresult >= 0) return reader;

            throw new ConversionException(
                $"Windows cannot open \"{Path.GetFileName(path)}\". The container or codec may need a Microsoft Store codec " +
                "extension (e.g. VP9, AV1 or HEVC Video Extensions).",
                new COMException("MFCreateSourceReaderFromURL failed", hresult));
        }
        finally
        {
            MediaFoundationRuntime.Release(attributes);
        }
    }

    /// <summary>Lists every stream with its native media type.</summary>
    public static List<StreamDescription> EnumerateStreams(IMFSourceReader reader)
    {
        var streams = new List<StreamDescription>();
        for (var streamIndex = 0;; streamIndex++)
        {
            var hresult = reader.GetNativeMediaType(streamIndex, 0, out var nativeType);
            if (hresult == MediaFoundationConstants.InvalidStreamNumber) break;
            if (hresult < 0) continue;

            try
            {
                MediaFoundationRuntime.Check(nativeType.GetMajorType(out var majorType), "Read major type");
                var subtype = nativeType.GetGuidOrDefault(MediaFoundationGuids.Subtype);
                streams.Add(new StreamDescription(streamIndex, majorType, subtype, MediaCodecNames.Describe(subtype)));
            }
            finally
            {
                MediaFoundationRuntime.Release(nativeType);
            }
        }

        return streams;
    }
}
