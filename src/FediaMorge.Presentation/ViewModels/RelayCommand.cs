// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Windows.Input;

namespace FediaMorge.Presentation.ViewModels;

/// <summary>A synchronous <see cref="ICommand" /> backed by delegates.</summary>
/// <param name="execute">The action to run.</param>
/// <param name="canExecute">Optional availability check.</param>
public sealed class RelayCommand(Action execute, Func<bool>? canExecute = null) : ICommand
{
    /// <inheritdoc />
    public event EventHandler? CanExecuteChanged;

    /// <inheritdoc />
    public bool CanExecute(object? parameter)
    {
        return canExecute?.Invoke() ?? true;
    }

    /// <inheritdoc />
    public void Execute(object? parameter)
    {
        execute();
    }

    /// <summary>Asks bound controls to re-query <see cref="CanExecute" />.</summary>
    public void NotifyCanExecuteChanged()
    {
        CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
