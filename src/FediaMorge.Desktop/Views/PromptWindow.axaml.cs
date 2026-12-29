// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using FediaMorge.Common.Services;
using FediaMorge.Desktop.Models;

namespace FediaMorge.Desktop.Views;

/// <summary>Asks for one or more texts, or just whether to go on.</summary>
public sealed partial class PromptWindow : Window
{
    private readonly List<TextBox> _boxes = [];
    private IReadOnlyList<PromptField> _fields = [];

    /// <summary>Creates the window.</summary>
    public PromptWindow()
    {
        InitializeComponent();
        Opened += (_, _) => _boxes.FirstOrDefault()?.Focus();
    }

    /// <summary>Asks for texts; returns null when the user cancels.</summary>
    /// <param name="owner">Something in the window that asks.</param>
    /// <param name="titleKey">The localization key of the title.</param>
    /// <param name="fields">The texts to ask for.</param>
    public static Task<IReadOnlyList<string>?> AskAsync(Visual owner, string titleKey, params PromptField[] fields)
    {
        var window = new PromptWindow { Title = LocalizationService.Instance.Get(titleKey), _fields = fields };
        window.Message.IsVisible = false;
        foreach (var field in fields) window.AddBox(field);
        window.UpdateAccept();
        return window.ShowDialog<IReadOnlyList<string>?>((Window)GetTopLevel(owner)!);
    }

    /// <summary>Asks whether to go on.</summary>
    public static async Task<bool> ConfirmAsync(Visual owner, string titleKey, string message)
    {
        var window = new PromptWindow { Title = LocalizationService.Instance.Get(titleKey) };
        window.Message.Text = message;
        return await window.ShowDialog<IReadOnlyList<string>?>((Window)GetTopLevel(owner)!) is not null;
    }

    private void AddBox(PromptField field)
    {
        var box = new TextBox { Text = field.Value };
        box.TextChanged += (_, _) => UpdateAccept();
        _boxes.Add(box);
        Fields.Children.Add(new StackPanel
        {
            Spacing = 4, Children = { new TextBlock { Text = LocalizationService.Instance.Get(field.Label) }, box }
        });
    }

    private void UpdateAccept()
    {
        Accept.IsEnabled = _boxes.Zip(_fields)
            .All(pair => pair.Second.IsValid?.Invoke((pair.First.Text ?? string.Empty).Trim()) != false);
    }

    private void OnAcceptClick(object? sender, RoutedEventArgs args)
    {
        Close(_boxes.Select(box => (box.Text ?? string.Empty).Trim()).ToList());
    }

    private void OnCancelClick(object? sender, RoutedEventArgs args)
    {
        Close(null);
    }
}
