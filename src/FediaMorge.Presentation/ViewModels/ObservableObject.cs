// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace FediaMorge.Presentation.ViewModels;

/// <summary>
///     Base class for view models. Property-change notifications raised from background threads are marshalled to
///     the UI thread automatically, because WinUI bindings must be updated on the thread that owns the UI.
/// </summary>
public abstract class ObservableObject : INotifyPropertyChanged
{
    private readonly SynchronizationContext? _uiContext = SynchronizationContext.Current;
    private readonly int _uiThreadId = Environment.CurrentManagedThreadId;

    /// <inheritdoc />
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>Runs <paramref name="action" /> on the UI thread (immediately when already there).</summary>
    protected void RunOnUiThread(Action action)
    {
        if (_uiContext is null || Environment.CurrentManagedThreadId == _uiThreadId) action();
        else _uiContext.Post(_ => action(), null);
    }

    /// <summary>Sets <paramref name="field" /> and raises <see cref="PropertyChanged" /> when the value changed.</summary>
    protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    /// <summary>Raises <see cref="PropertyChanged" /> on the UI thread.</summary>
    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        RunOnUiThread(() => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName)));
    }
}
