// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Diagnostics;
using System.Reflection;

namespace FediaMorge.SelfTest.Helpers;

/// <summary>Discovers and runs every <see cref="SelfTestAttribute" /> method, printing a summary.</summary>
internal static class SelfTestRunner
{
    /// <summary>Runs all tests whose "Class.Method" name contains <paramref name="filter" />; returns the process exit code.</summary>
    public static async Task<int> RunAsync(string? filter)
    {
        var tests = typeof(SelfTestRunner).Assembly.GetTypes()
            .SelectMany(type => type.GetMethods(BindingFlags.Public | BindingFlags.Static))
            .Where(method => method.GetCustomAttribute<SelfTestAttribute>() is not null)
            .Where(method => filter is null || FullName(method).Contains(filter, StringComparison.OrdinalIgnoreCase))
            .OrderBy(FullName)
            .ToList();

        int passed = 0, failed = 0, skipped = 0;
        foreach (var test in tests)
        {
            var outcome = await RunOneAsync(test);
            if (outcome == "PASS") passed++;
            else if (outcome == "SKIP") skipped++;
            else failed++;
        }

        Console.WriteLine($"\n{passed} passed, {failed} failed, {skipped} skipped.");
        return failed == 0 ? 0 : 1;
    }

    private static async Task<string> RunOneAsync(MethodInfo test)
    {
        var stopwatch = Stopwatch.StartNew();
        try
        {
            if (test.Invoke(null, null) is Task task) await task;
            Console.WriteLine($"PASS  {FullName(test)} ({stopwatch.ElapsedMilliseconds} ms)");
            return "PASS";
        }
        catch (Exception exception)
        {
            var actual = exception is TargetInvocationException { InnerException: { } inner } ? inner : exception;
            var outcome = actual is SelfTestSkippedException ? "SKIP" : "FAIL";
            Console.WriteLine($"{outcome}  {FullName(test)}: {actual.Message}");
            if (outcome == "FAIL" && actual is not CheckFailedException) Console.WriteLine(actual);
            return outcome;
        }
    }

    private static string FullName(MethodInfo method)
    {
        return $"{method.DeclaringType!.Name}.{method.Name}";
    }
}
