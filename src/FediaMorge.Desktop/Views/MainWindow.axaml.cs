// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.ComponentModel;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using FediaMorge.Desktop.Services;
using FediaMorge.Desktop.ViewModels;

namespace FediaMorge.Desktop.Views;

/// <summary>The main window. Its content is created again when the language changes.</summary>
public sealed partial class MainWindow : Window
{
    private const string KeyboardFocusClass = ":focus-visible";
    private readonly MainViewModel _main = null!;
    private readonly DesktopServices _services = null!;
    private WindowState _normalState;

    /// <summary>For the XAML loader only.</summary>
    public MainWindow()
    {
        InitializeComponent();
    }

    /// <summary>Creates the window.</summary>
    public MainWindow(MainViewModel main, DesktopServices services) : this()
    {
        _main = main;
        _services = services;
        main.PropertyChanged += OnMainChanged;
        AddHandler(DragDrop.DropEvent, OnDrop);
        AddHandler(KeyDownEvent, OnPreviewKeyDown, RoutingStrategies.Tunnel);
        services.Localization.LanguageChanged += (_, _) =>
        {
            main.RefreshTexts();
            ShowContent();
        };
        ShowContent();
    }

    private bool IsVideoShown => _main is { IsViewer: true, IsVideoOpen: true };

    /// <summary>The keys of the player and the viewer; boxes for text keep all of theirs.</summary>
    private void OnPreviewKeyDown(object? sender, KeyEventArgs args)
    {
        if (args.Source is TextBox) return;
        var command = args.Key switch
        {
            Key.Space => PlayPauseFor(args),
            Key.F11 or Key.Escape => null,
            _ => ViewerCommandFor(args)
        };
        if (args.Key == Key.F11) _main.IsFullScreen = !_main.IsFullScreen;
        else if (args.Key == Key.Escape && _main.IsFullScreen) _main.IsFullScreen = false;
        else if (command?.CanExecute(null) == true) command.Execute(null);
        else return;
        args.Handled = true;
    }

    /// <summary>
    ///     Space plays and pauses, except on a control that was reached with the keyboard. A button that was clicked
    ///     keeps the focus and would be pressed again otherwise.
    /// </summary>
    private RelayCommand? PlayPauseFor(KeyEventArgs args)
    {
        if (args.Source is Control control && control.Classes.Contains(KeyboardFocusClass)) return null;
        return IsVideoShown ? _main.Video.PlayPauseCommand : _main.Player.PlayPauseCommand;
    }

    /// <summary>The arrows skip in a video and lead through the pictures of a folder.</summary>
    private RelayCommand? ViewerCommandFor(KeyEventArgs args)
    {
        if (!_main.IsViewer || args.Source is Slider or ComboBox or ComboBoxItem) return null;
        return args.Key switch
        {
            Key.Left => IsVideoShown ? _main.Video.SkipBackCommand : _main.Image.PreviousCommand,
            Key.Right => IsVideoShown ? _main.Video.SkipForwardCommand : _main.Image.NextCommand,
            _ => null
        };
    }

    private void OnMainChanged(object? sender, PropertyChangedEventArgs args)
    {
        if (args.PropertyName != nameof(MainViewModel.IsFullScreen)) return;
        if (_main.IsFullScreen) _normalState = WindowState;
        WindowState = _main.IsFullScreen ? WindowState.FullScreen : _normalState;
        (Content as MainView)?.ShowFullScreen(_main.IsFullScreen);
    }

    private void ShowContent()
    {
        FlowDirection = _services.Localization.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
        Content = new MainView(_services) { DataContext = _main };
    }

    private void OnDrop(object? sender, DragEventArgs args)
    {
        var paths = args.DataTransfer.TryGetFiles()?.Select(item => item.TryGetLocalPath()).OfType<string>().ToList();
        if (paths is not null) _main.OpenPaths(paths);
    }
}
