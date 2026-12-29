// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.App.ViewModels.Music;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace FediaMorge.App.Views.Music;

/// <summary>The mini player's content: cover, title, progress, transport buttons and volume.</summary>
public sealed partial class MiniPlayerView : UserControl
{
    /// <summary>Creates the content for <paramref name="viewModel" />.</summary>
    public MiniPlayerView(MusicPlayerViewModel viewModel)
    {
        ViewModel = viewModel;
        InitializeComponent();
    }

    public MusicPlayerViewModel ViewModel { get; }

    /// <summary>Raised when the user asks for the full player window.</summary>
    public event EventHandler? FullPlayerRequested;

    /// <summary>x:Bind helper.</summary>
    public Visibility VisibleWhen(bool condition)
    {
        return condition ? Visibility.Visible : Visibility.Collapsed;
    }

    /// <summary>x:Bind helper.</summary>
    public Visibility CollapsedWhen(bool condition)
    {
        return condition ? Visibility.Collapsed : Visibility.Visible;
    }

    /// <summary>x:Bind helper.</summary>
    public Visibility VisibleWhenText(string? text)
    {
        return string.IsNullOrEmpty(text) ? Visibility.Collapsed : Visibility.Visible;
    }

    /// <summary>The small cover follows the skin's cover shape (a disc for record-style skins).</summary>
    public void ApplySkin(SkinDefinition skin)
    {
        CoverFrame.CornerRadius = new CornerRadius(skin.Layout.CoverShape switch
        {
            CoverShape.Circle => CoverFrame.Width / 2,
            CoverShape.Square => 0,
            _ => skin.Shape.CornerRadius
        });
    }

    private void OnFullPlayerClick(object sender, RoutedEventArgs e)
    {
        FullPlayerRequested?.Invoke(this, EventArgs.Empty);
    }
}
