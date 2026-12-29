// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Diagnostics;

namespace FediaMorge.FFmpeg.Helpers;

/// <summary>A running ffmpeg program. Disposing stops it, also while another thread reads its output.</summary>
internal sealed class FFmpegProcess : IDisposable
{
    private const int ErrorLinesKept = 4;
    private const int ExitWaitMilliseconds = 2000;
    private readonly Queue<string> _errorLines = [];
    private readonly Process _process;

    private FFmpegProcess(Process process)
    {
        _process = process;
        process.ErrorDataReceived += OnErrorLine;
        process.BeginErrorReadLine();
        Output = process.StandardOutput.BaseStream;
    }

    /// <summary>What the program writes to its standard output.</summary>
    public Stream Output { get; }

    /// <summary>The operating system's number of the process.</summary>
    public int ProcessId => _process.Id;

    /// <summary>The last lines of the error output.</summary>
    public string ErrorText
    {
        get
        {
            lock (_errorLines) return string.Join(Environment.NewLine, _errorLines);
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        try
        {
            if (!_process.HasExited)
            {
                _process.Kill();
                _process.WaitForExit(ExitWaitMilliseconds); // files it had open can be deleted afterwards
            }
        }
        catch (InvalidOperationException)
        {
            // It ended by itself at the same moment.
        }

        _process.Dispose();
    }

    /// <summary>Starts a program with <paramref name="arguments" />; no shell is involved.</summary>
    public static FFmpegProcess Start(string program, IEnumerable<string> arguments)
    {
        var start = new ProcessStartInfo(program, arguments)
        {
            RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false, CreateNoWindow = true
        };
        return new FFmpegProcess(Process.Start(start)!);
    }

    /// <summary>Runs a program to its end and returns everything it wrote.</summary>
    /// <exception cref="ConversionException">The program reports an error.</exception>
    public static async Task<byte[]> RunAsync(string program, IEnumerable<string> arguments,
        CancellationToken cancellationToken)
    {
        using var process = Start(program, arguments);
        using var output = new MemoryStream();
        await process.Output.CopyToAsync(output, cancellationToken).ConfigureAwait(false);
        await process.WaitAsync(cancellationToken).ConfigureAwait(false);
        return output.ToArray();
    }

    /// <summary>Waits for the end of the program.</summary>
    /// <exception cref="ConversionException">The program reports an error.</exception>
    public async Task WaitAsync(CancellationToken cancellationToken)
    {
        await _process.WaitForExitAsync(cancellationToken).ConfigureAwait(false);
        if (_process.ExitCode != 0) throw new ConversionException($"ffmpeg: {ErrorText}");
    }

    /// <summary>True when the program, whose output has just ended, reports an error.</summary>
    public bool HasFailed()
    {
        return _process.WaitForExit(ExitWaitMilliseconds) && _process.ExitCode != 0;
    }

    private void OnErrorLine(object sender, DataReceivedEventArgs args)
    {
        if (string.IsNullOrWhiteSpace(args.Data)) return;
        lock (_errorLines)
        {
            _errorLines.Enqueue(args.Data.Trim());
            if (_errorLines.Count > ErrorLinesKept) _errorLines.Dequeue();
        }
    }
}
