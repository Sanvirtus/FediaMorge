// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Runtime.InteropServices;
using FediaMorge.Common.Helpers;
using Microsoft.Win32;

namespace FediaMorge.Shell.Services;

/// <summary>
///     Adds/removes the Explorer right-click menu ("Convert to ▸ PNG / WebP / MP4 …", "Extract here", "Add to archive").
/// </summary>
/// <remarks>
///     <para>
///         Safety: everything is written below
///         <c>HKEY_CURRENT_USER\Software\Classes\SystemFileAssociations\&lt;ext&gt;\shell</c>
///         under keys prefixed with <c>FediaMorge.</c>. No admin rights are needed, no existing file associations are
///         touched, and <see cref="Unregister" /> deletes only FediaMorge's own keys.
///     </para>
///     <para>
///         On Windows 11 these classic verbs appear under "Show more options" (Shift+F10). The compact top-level
///         Windows 11 menu requires an MSIX-packaged IExplorerCommand handler, which is out of scope for a portable app.
///     </para>
/// </remarks>
public sealed partial class ShellIntegrationService : IShellIntegrationService
{
    internal const string ConvertVerb = "FediaMorge.ConvertTo";
    internal const string OpenVerb = "FediaMorge.Open";
    private const string AssociationsRoot = @"Software\Classes\SystemFileAssociations";
    private const string KeyPrefix = "FediaMorge.";
    private const int ShcneAssocChanged = 0x08000000;
    private const uint ShcnfIdList = 0x0000;

    /// <inheritdoc />
    public void Register(ShellRegistration registration)
    {
        if (!File.Exists(registration.ExecutablePath))
            throw new FileNotFoundException("FediaMorge executable not found.", registration.ExecutablePath);

        // Start from a clean slate so removed formats disappear from the menu.
        RemoveAll();

        foreach (var extension in MediaFormats.ImageInputExtensions)
            RegisterExtension(extension, registration, registration.ImageTargets);

        foreach (var extension in MediaFormats.VideoInputExtensions)
            RegisterExtension(extension, registration, registration.VideoTargets);

        // Audio files get "Open" (plays in the music player) and the audio formats chosen for them.
        foreach (var extension in MediaFormats.AudioInputExtensions)
            RegisterExtension(extension, registration, registration.AudioTargets);

        // Playlists can only be opened (imported into the music player).
        foreach (var extension in MediaFormats.PlaylistExtensions)
            RegisterExtension(extension, registration, []);

        RegisterArchives(registration);

        NotifyShell();
    }

    /// <inheritdoc />
    public void Unregister()
    {
        RemoveAll();
        NotifyShell();
    }

    /// <inheritdoc />
    public bool IsRegistered()
    {
        foreach (var extension in AllExtensions())
        {
            using var key = Registry.CurrentUser.OpenSubKey($@"{AssociationsRoot}\{extension}\shell\{ConvertVerb}");
            if (key is not null) return true;
        }

        return false;
    }

    /// <inheritdoc />
    public string? GetRegisteredExecutablePath()
    {
        foreach (var extension in AllExtensions().Concat(ArchiveExtensions))
        {
            using var command =
                Registry.CurrentUser.OpenSubKey($@"{AssociationsRoot}\{extension}\shell\{OpenVerb}\command");
            if (command?.GetValue(string.Empty) is string commandLine) return ReadQuotedExecutable(commandLine);
        }

        return null;
    }

    /// <inheritdoc />
    public bool IsRegisteredFor(string extension)
    {
        using var key = Registry.CurrentUser.OpenSubKey($@"{AssociationsRoot}\{extension}\shell\{OpenVerb}");
        return key is not null;
    }

    /// <summary>Extracts the path from a command line that starts with a quoted executable ("C:\…\FediaMorge.exe" "%1").</summary>
    private static string? ReadQuotedExecutable(string commandLine)
    {
        const char Quote = '"';
        if (!commandLine.StartsWith(Quote)) return null;
        var closingQuote = commandLine.IndexOf(Quote, 1);
        return closingQuote > 1 ? commandLine[1..closingQuote] : null;
    }

    /// <summary>Builds the command line Explorer runs for a "Convert to" entry.</summary>
    internal static string BuildConvertCommand(string executablePath, string formatId)
    {
        return $"\"{executablePath}\" --convert \"%1\" --to {formatId}";
    }

    private static IEnumerable<string> AllExtensions()
    {
        return MediaFormats.ImageInputExtensions.Concat(MediaFormats.VideoInputExtensions)
            .Concat(MediaFormats.AudioInputExtensions).Concat(MediaFormats.PlaylistExtensions);
    }

    private static void RegisterExtension(string extension, ShellRegistration registration,
        IReadOnlyList<MediaFormat> targets)
    {
        var shellPath = $@"{AssociationsRoot}\{extension}\shell";
        RegisterOpenVerb(shellPath, registration);

        var formats = targets.Where(format => !MediaFormats.IsSameFormat(extension, format)).ToList();
        if (formats.Count > 0) RegisterConvertMenu(shellPath, registration, formats);
    }

    private static void RegisterOpenVerb(string shellPath, ShellRegistration registration)
    {
        var executablePath = registration.ExecutablePath;
        using var open = Registry.CurrentUser.CreateSubKey($@"{shellPath}\{OpenVerb}");
        open.SetValue("MUIVerb", registration.OpenLabel);
        open.SetValue("Icon", $"\"{executablePath}\",0");
        open.SetValue("MultiSelectModel", "Player"); // more than 15 selected songs still open (they join one playlist)
        using var command = open.CreateSubKey("command");
        command.SetValue(string.Empty, $"\"{executablePath}\" \"%1\"");
    }

    private static void RegisterConvertMenu(string shellPath, ShellRegistration registration, List<MediaFormat> formats)
    {
        var executablePath = registration.ExecutablePath;

        // "Convert to ▸" cascading menu: an empty SubCommands value + nested "shell" key.
        using var convert = Registry.CurrentUser.CreateSubKey($@"{shellPath}\{ConvertVerb}");
        convert.SetValue("MUIVerb", registration.ConvertToLabel);
        convert.SetValue("Icon", $"\"{executablePath}\",0");
        convert.SetValue("SubCommands", string.Empty);

        // Lets users convert many selected files at once; the jobs are queued in one background process.
        convert.SetValue("MultiSelectModel", "Player");

        for (var position = 0; position < formats.Count; position++)
        {
            // The numeric prefix keeps Explorer's alphabetical ordering identical to ours.
            using var item = convert.CreateSubKey($@"shell\{position:00}_{formats[position].Id}");
            item.SetValue("MUIVerb", formats[position].DisplayName);
            using var command = item.CreateSubKey("command");
            command.SetValue(string.Empty, BuildConvertCommand(executablePath, formats[position].Id));
        }
    }

    private static void RemoveAll()
    {
        foreach (var shellPath in AllShellPaths())
        {
            using var shell = Registry.CurrentUser.OpenSubKey(shellPath, true);
            if (shell is null) continue;

            // Only ever delete our own keys.
            foreach (var name in shell.GetSubKeyNames()
                         .Where(name => name.StartsWith(KeyPrefix, StringComparison.Ordinal)))
                shell.DeleteSubKeyTree(name, false);
        }
    }

    private static void NotifyShell()
    {
        SHChangeNotify(ShcneAssocChanged, ShcnfIdList, IntPtr.Zero, IntPtr.Zero);
    }

    [LibraryImport("shell32.dll")]
    private static partial void SHChangeNotify(int wEventId, uint uFlags, IntPtr dwItem1, IntPtr dwItem2);
}
