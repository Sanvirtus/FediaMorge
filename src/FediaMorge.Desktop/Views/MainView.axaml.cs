// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using FediaMorge.Desktop.Services;
using FediaMorge.Desktop.ViewModels;

namespace FediaMorge.Desktop.Views;

/// <summary>Everything inside the main window: the page buttons, the page and the player.</summary>
public sealed partial class MainView : UserControl
{
    private const double NavigationGap = 12;
    private readonly DesktopServices _services = null!;

    /// <summary>For the XAML loader only.</summary>
    public MainView()
    {
        InitializeComponent();
    }

    /// <summary>Creates the view.</summary>
    public MainView(DesktopServices services) : this()
    {
        _services = services;
        ArchivePage.OpenArchiveRequested += (_, path) => services.ReportFailure(Main.OpenArchiveAsync(path));
    }

    private MainViewModel Main => (MainViewModel)DataContext!;

    /// <summary>In full screen the page fills everything.</summary>
    public void ShowFullScreen(bool isFullScreen)
    {
        Particles.IsVisible = !isFullScreen; // nobody sees them behind the video
        Frame.Margin = new Thickness(isFullScreen ? 0 : NavigationGap);
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs args)
    {
        base.OnAttachedToVisualTree(args);
        _services.AppearanceChanged += OnAppearanceChanged;
        ShowSkin();
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs args)
    {
        _services.AppearanceChanged -= OnAppearanceChanged;
        base.OnDetachedFromVisualTree(args);
    }

    private void OnAppearanceChanged(object? sender, EventArgs args)
    {
        ShowSkin();
    }

    private void ShowSkin()
    {
        var skin = _services.Skins.Find(_services.Settings.Current.SkinId);
        Backdrop.Show(skin);
        Particles.Show(skin);
        var isLeft = skin.Layout.Navigation == NavigationPlacement.Left;
        var isBottom = skin.Layout.Navigation == NavigationPlacement.Bottom;
        PageButtons.Orientation = isLeft ? Orientation.Vertical : Orientation.Horizontal;
        DockPanel.SetDock(Navigation, isLeft ? Dock.Left : isBottom ? Dock.Bottom : Dock.Top);
        Navigation.Padding = isLeft ? new Thickness(0, 0, NavigationGap, 0)
            : isBottom ? new Thickness(0, NavigationGap, 0, 0) : new Thickness(0, 0, 0, NavigationGap);
    }
}
