// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using Windows.Graphics.Imaging;
using FediaMorge.Common.Helpers;
using FediaMorge.Imaging.Helpers;
using FediaMorge.Imaging.Services;
using FediaMorge.SelfTest.Helpers;

namespace FediaMorge.SelfTest.WindowsOnly;

/// <summary>Image codec and conversion tests.</summary>
internal static class ImagingTests
{
    [SelfTest]
    public static void QoiRoundTripIsLossless()
    {
        var image = TestImages.Create();
        var decoded = QoiDecoder.Decode(QoiEncoder.Encode(image));
        Check.SequenceEqual(image.Pixels, decoded.Pixels, "QOI pixels");
    }

    [SelfTest]
    public static void TgaRoundTripIsLossless()
    {
        var image = TestImages.Create();
        var decoded = TgaDecoder.Decode(TgaEncoder.Encode(image));
        Check.SequenceEqual(image.Pixels, decoded.Pixels, "TGA pixels");
    }

    [SelfTest]
    public static async Task WebpLosslessDecodesBitExactWithWindowsCodec()
    {
        foreach (var image in new[] { TestImages.Create(), TestImages.Create(1, 1), TestImages.Create(300, 7, false) })
        {
            var webp = WebpLosslessEncoder.Encode(image);
            RawImage decoded;
            try
            {
                decoded = await WicImageCodec.DecodeAsync(webp, CancellationToken.None);
            }
            catch (Exception exception) when (exception is not CheckFailedException)
            {
                throw new SelfTestSkippedException($"no WebP decoder installed ({exception.Message})");
            }

            Check.Equal(image.Width, decoded.Width, "width");
            ReportFirstDifference(image, decoded);
            Check.SequenceEqual(image.Pixels, decoded.Pixels, $"WebP pixels {image.Width}×{image.Height}");
        }
    }

    [SelfTest]
    public static async Task ConvertsPngToEveryAvailableFormat()
    {
        var service = new ImageConversionService();
        var source = TestFiles.PathFor("source.png");
        await File.WriteAllBytesAsync(source,
            await service.EncodeAsync(TestImages.Create(), MediaFormats.Find(MediaKind.Image, "png")!));

        foreach (var target in service.GetAvailableTargets().Where(format => format.Id != "png"))
        {
            var result = await service.ConvertAsync(source, target);
            Check.That(new FileInfo(result.OutputPath).Length > 0, $"{target.Id} output is empty");
            Console.WriteLine($"      png → {target.Id}: {new FileInfo(result.OutputPath).Length} bytes");
        }
    }

    [SelfTest]
    public static async Task ConvertedJpegHasNoTransparencyAndKeepsSize()
    {
        var service = new ImageConversionService();
        var source = TestFiles.PathFor("alpha.qoi");
        await File.WriteAllBytesAsync(source, QoiEncoder.Encode(TestImages.Create()));

        var result = await service.ConvertAsync(source, MediaFormats.Find(MediaKind.Image, "jpg")!);
        var decoded = await service.DecodeAsync(result.OutputPath);
        Check.Equal(97, decoded.Width, "width");
        Check.That(!decoded.HasTransparency(), "JPEG output must be opaque");
    }

    [SelfTest]
    public static async Task WicPngRoundTripIsLossless()
    {
        var image = TestImages.Create();
        var png = await WicImageCodec.EncodeAsync(image, BitmapEncoder.PngEncoderId, null, true);
        var decoded = await WicImageCodec.DecodeAsync(png, CancellationToken.None);
        ReportFirstDifference(image, decoded);
        Check.SequenceEqual(image.Pixels, decoded.Pixels, "PNG pixels");
    }

    private static void ReportFirstDifference(RawImage expected, RawImage actual)
    {
        var differences = 0;
        for (var byteIndex = 0; byteIndex < expected.Pixels.Length; byteIndex++)
        {
            if (expected.Pixels[byteIndex] == actual.Pixels[byteIndex]) continue;
            if (differences++ < 5)
            {
                var pixel = byteIndex / 4;
                Console.WriteLine(
                    $"      {expected.Width}×{expected.Height} pixel ({pixel % expected.Width},{pixel / expected.Width}) channel {byteIndex % 4}: expected {expected.Pixels[byteIndex]} got {actual.Pixels[byteIndex]} (alpha {expected.Pixels[pixel * 4 + 3]})");
            }
        }

        if (differences > 0) Console.WriteLine($"      {differences} differing bytes of {expected.Pixels.Length}");
    }

    [SelfTest]
    public static void OutputNamesNeverOverwrite()
    {
        var input = TestFiles.PathFor("photo.png");
        File.WriteAllText(input, "x");
        var first = OutputPathHelper.GetConvertedPath(input, ".webp");
        File.WriteAllText(first, "x");
        var second = OutputPathHelper.GetConvertedPath(input, "webp");
        Check.Equal("photo_converted.webp", Path.GetFileName(first), "first name");
        Check.Equal("photo_converted (2).webp", Path.GetFileName(second), "second name");
    }
}
