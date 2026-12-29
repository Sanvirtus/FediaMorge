// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Audio.Services;

/// <summary>Opens the sound output of the system the program runs on.</summary>
public static class PcmDeviceFactory
{
    /// <summary>Opens the default output for stereo sound at <paramref name="sampleRate" />.</summary>
    /// <exception cref="AudioOutputException">There is none.</exception>
    public static IPcmDevice Open(int sampleRate)
    {
        try
        {
            if (OperatingSystem.IsWindows()) return new WindowsPcmDevice(sampleRate);
            if (OperatingSystem.IsMacOS()) return new MacPcmDevice(sampleRate);
            if (OperatingSystem.IsLinux()) return new LinuxPcmDevice(sampleRate);
        }
        catch (Exception exception) when (exception is DllNotFoundException or EntryPointNotFoundException)
        {
            throw new AudioOutputException("The sound library of the system is missing (on Linux: libasound2).",
                exception);
        }

        throw new AudioOutputException("Sound is not supported on this system.");
    }
}
