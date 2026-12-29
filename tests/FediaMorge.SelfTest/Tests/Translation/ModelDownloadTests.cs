// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Net;
using FediaMorge.Common.Services;
using FediaMorge.SelfTest.Helpers;
using FediaMorge.Translation.Helpers;
using FediaMorge.Translation.Services;

namespace FediaMorge.SelfTest.Tests.Translation;

/// <summary>Downloading translation models, against a stand-in for Hugging Face.</summary>
internal static class ModelDownloadTests
{
    private const string BaseUrl = "https://models.test/";
    private const string WeightsFile = "weights.bin";
    private const int WeightsLength = 64 * 1024 * 1024;
    private const int MaximumReports = 250;

    [SelfTest]
    public static async Task MissingModelIsReportedAsUnavailable()
    {
        foreach (var status in new[] { HttpStatusCode.Unauthorized, HttpStatusCode.NotFound })
        {
            using var client = new HttpClient(new StubHttpHandler(_ => new HttpResponseMessage(status)));
            var downloader = new ModelFileDownloader(client, BaseUrl, TestFiles.PathFor("missing-model"));
            var isUnavailable = false;
            try
            {
                await downloader.DownloadAsync(["config.json"], [WeightsFile], null, CancellationToken.None);
            }
            catch (ConversionException)
            {
                isUnavailable = true; // "Download all" skips such a pair and goes on with the next one
            }

            Check.That(isUnavailable, $"HTTP {(int)status} should mean that the model does not exist");
        }
    }

    [SelfTest]
    public static async Task ProgressIsReportedSparingly()
    {
        using var client = new HttpClient(new StubHttpHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new ByteArrayContent(new byte[WeightsLength])
        }));
        var reports = new ProgressRecorder();
        await new ModelFileDownloader(client, BaseUrl, TestFiles.PathFor("model"))
            .DownloadAsync([], [WeightsFile], reports, CancellationToken.None);

        Check.That(reports.Values.Count <= MaximumReports, $"{reports.Values.Count} reports would freeze the window");
        Check.That(reports.Values.SequenceEqual(reports.Values.Order()), "progress never goes back");
        Check.Equal(1.0, reports.Values[^1], "ends at 100 %");
    }

    [SelfTest]
    public static async Task SharedModelIsDownloadedOnce()
    {
        var requests = new List<string>();
        using var client = new HttpClient(new StubHttpHandler(address =>
        {
            requests.Add(address.AbsolutePath);
            return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("{}") };
        }));
        var models = CreateManager(client, "shared-models");
        Check.Equal(0.3, models.EstimateDownloadGigabytes([("en", "te"), ("en", "ta")]), "one model for both");

        await models.DownloadAsync("en", "te");
        var requestsForFirst = requests.Count;
        Check.That(requests.All(path => path.Contains("/opus-mt-en-dra/")), "the listed model is requested");

        var second = await models.DownloadAsync("en", "ta");
        Check.Equal(requestsForFirst, requests.Count, "the second language needs no download");
        Check.Equal("ta", second.TargetLanguage, "it is installed for its own language");

        await models.DeleteAsync(models.GetInstalledModels().First(model => model.TargetLanguage == "te"));
        Check.That(models.FindRoute("en", "ta") is not null &&
                   File.Exists(Path.Combine(second.DirectoryPath, "config.json")),
            "deleting one language keeps the other");
    }

    [SelfTest]
    public static async Task PairsWithoutUsableModelAreRefused()
    {
        using var client = new HttpClient(new StubHttpHandler(_ => throw new InvalidOperationException("no request")));
        var models = CreateManager(client, "no-models");
        Check.That(!models.IsOffered("fa", "en") && models.IsOffered("en", "fa"), "Persian works in one direction");
        var isRefused = false;
        try
        {
            await models.DownloadAsync("fa", "en");
        }
        catch (ConversionException)
        {
            isRefused = true;
        }

        Check.That(isRefused, "refused before any request");
    }

    private static TranslationModelManager CreateManager(HttpClient client, string folder)
    {
        var settings = new SettingsService(TestFiles.PathFor(folder + ".json"));
        settings.Current.TranslationModelsDirectory = TestFiles.PathFor(folder);
        return new TranslationModelManager(settings, client);
    }
}
