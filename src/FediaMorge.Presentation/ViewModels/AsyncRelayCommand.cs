// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Windows.Input;

namespace FediaMorge.Presentation.ViewModels;

/// <summary>
///     An asynchronous <see cref="ICommand" />. It is disabled while running, and exceptions are routed to
///     <paramref name="onError" /> instead of crashing the app from an async-void handler.
/// </summary>
/// <param name="execute">The asynchronous work.</param>
/// <param name="onError">Receives any exception thrown by <paramref name="execute" />.</param>
/// <param name="canExecute">Optional availability check.</param>
public sealed class AsyncRelayCommand(Func<Task> execute, Action<Exception> onError, Func<bool>? canExecute = null)
    : ICommand
{
    private bool _isRunning;

    /// <inheritdoc />
    public event EventHandler? CanExecuteChanged;

    /// <inheritdoc />
    public bool CanExecute(object? parameter)
    {
        return !_isRunning && (canExecute?.Invoke() ?? true);
    }

    /// <inheritdoc />
    public async void Execute(object? parameter)
    {
        _isRunning = true;
        NotifyCanExecuteChanged();
        try
        {
            await execute();
        }
        catch (Exception exception)
        {
            onError(exception);
        }
        finally
        {
            _isRunning = false;
            NotifyCanExecuteChanged();
        }
    }

    /// <summary>Asks bound controls to re-query <see cref="CanExecute" />.</summary>
    public void NotifyCanExecuteChanged()
    {
        CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
