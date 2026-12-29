// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Presentation.Helpers;

namespace FediaMorge.Presentation.ViewModels.Settings;

/// <summary>An installed translation model row with a delete button.</summary>
public sealed class InstalledModelViewModel(
    TranslationModelInfo model,
    Func<TranslationModelInfo, Task> delete,
    Action<Exception> onError)
{
    public string Label { get; } = $"{model.DisplayName} · {DisplayFormatter.FileSize(model.SizeBytes)}";

    public AsyncRelayCommand DeleteCommand { get; } = new(() => delete(model), onError);
}
