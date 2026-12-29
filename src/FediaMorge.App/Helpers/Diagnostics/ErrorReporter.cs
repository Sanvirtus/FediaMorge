// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Common.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace FediaMorge.App.Helpers.Diagnostics;

/// <summary>
///     Turns unexpected errors into a log entry and a message, so that nothing fails silently. Errors the app survives
///     are shown in its window; errors that end it are shown in a Windows message box.
/// </summary>
public static class ErrorReporter
{
    /// <summary>Errors already shown: a failing timer must not open the same dialog again and again.</summary>
    private static readonly HashSet<string> ShownErrors = [];

    private static bool _isShowing;

    /// <summary>False for installer commands, which must never wait for a click.</summary>
    public static bool ShowsMessages { get; set; }

    /// <summary>Set by the app: receives every unexpected error, on any thread.</summary>
    public static Action<Exception>? Handler { get; set; }

    /// <summary>Catches everything no other handler catches, on every thread.</summary>
    public static void Install()
    {
        AppDomain.CurrentDomain.UnhandledException += (_, args) =>
        {
            if (args.ExceptionObject is Exception exception) ReportFatal(exception);
        };
        TaskScheduler.UnobservedTaskException += (_, args) =>
        {
            DiagnosticLog.WriteError("background task", args.Exception);
            args.SetObserved();
        };
    }

    /// <summary>Opens the log folder, creating it when nothing was ever logged.</summary>
    public static void OpenLogFolder()
    {
        Directory.CreateDirectory(DiagnosticLog.DirectoryPath);
        ShellLauncher.RevealInExplorer(DiagnosticLog.DirectoryPath);
    }

    /// <summary>Passes an unexpected error to the app; before there is one, the error is fatal.</summary>
    public static void Report(Exception exception)
    {
        if (Handler is { } handler) handler(exception);
        else ReportFatal(exception);
    }

    /// <summary>Logs an error that ends the program and says so.</summary>
    public static void ReportFatal(Exception exception)
    {
        DiagnosticLog.WriteError("fatal", exception);
        if (!ShowsMessages || _isShowing) return;
        _isShowing = true; // the program is ending: one message is enough
        NativeMessageBox.ShowError(
            LocalizationService.Instance.Format("Error_FatalMessage", DiagnosticLog.FilePath), ProductInfo.DisplayName);
    }

    /// <summary>Logs an error the program survives and shows it once in <paramref name="window" />.</summary>
    public static async Task ReportAsync(Exception exception, Window window)
    {
        DiagnosticLog.WriteError("unexpected", exception);
        if (_isShowing || !ShownErrors.Add(Signature(exception))) return;
        _isShowing = true;
        try
        {
            await ShowDialogAsync(exception, window);
        }
        catch (Exception dialogError)
        {
            // Another dialog is open, or the window cannot show one any more.
            DiagnosticLog.WriteError("error dialog", dialogError);
            NativeMessageBox.ShowError(
                $"{LocalizationService.Instance.Get("Error_Message")}\n\n{exception.Message}\n\n{DiagnosticLog.FilePath}",
                ProductInfo.DisplayName);
        }
        finally
        {
            _isShowing = false;
        }
    }

    private static async Task ShowDialogAsync(Exception exception, Window window)
    {
        var localization = LocalizationService.Instance;
        var root = (FrameworkElement)window.Content;
        var details = new TextBlock
        {
            Text = exception.Message, TextWrapping = TextWrapping.Wrap, IsTextSelectionEnabled = true, Opacity = 0.7
        };
        var message = new TextBlock { Text = localization.Get("Error_Message"), TextWrapping = TextWrapping.Wrap };
        var dialog = new ContentDialog
        {
            XamlRoot = root.XamlRoot,
            Title = localization.Get("Error_Title"),
            Content = new StackPanel { Spacing = 12, Children = { message, details } },
            PrimaryButtonText = localization.Get("Error_OpenLog"),
            CloseButtonText = localization.Get("Window_Close"),
            DefaultButton = ContentDialogButton.Close,
            RequestedTheme = root.ActualTheme,
            FlowDirection = localization.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight
        };
        if (await dialog.ShowAsync() == ContentDialogResult.Primary) OpenLogFolder();
    }

    /// <summary>The kind of error and the place it came from.</summary>
    private static string Signature(Exception exception)
    {
        return $"{exception.GetType().FullName}|{exception.StackTrace?.Split('\n').FirstOrDefault()}";
    }
}
