// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.App.Helpers.Diagnostics;

/// <summary>For tasks nobody waits for.</summary>
public static class TaskErrorExtensions
{
    /// <summary>Lets <paramref name="task" /> run on its own and reports its failure; a cancelled task is no failure.</summary>
    public static async void ReportFailure(this Task task)
    {
        try
        {
            await task;
        }
        catch (OperationCanceledException)
        {
            // Cancelled on purpose.
        }
        catch (Exception exception)
        {
            ErrorReporter.Report(exception);
        }
    }
}
