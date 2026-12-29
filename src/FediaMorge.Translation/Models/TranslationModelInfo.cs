// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Translation.Models;

/// <summary>An installed OPUS-MT model.</summary>
/// <param name="SourceLanguage">Source language code from the folder name (e.g. "en").</param>
/// <param name="TargetLanguage">Target language code from the folder name (e.g. "de", or a group such as "ROMANCE").</param>
/// <param name="DirectoryPath">Folder containing config.json, vocab.json, *.spm and the weights.</param>
/// <param name="SizeBytes">Total size on disk.</param>
public sealed record TranslationModelInfo(
    string SourceLanguage,
    string TargetLanguage,
    string DirectoryPath,
    long SizeBytes)
{
    /// <summary>"en → de" label.</summary>
    public string DisplayName => $"{SourceLanguage} → {TargetLanguage}";

    /// <inheritdoc />
    public override string ToString()
    {
        return DisplayName;
    }
}
