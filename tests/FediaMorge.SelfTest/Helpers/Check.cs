// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.SelfTest.Helpers;

/// <summary>Minimal assertions; a failing check throws <see cref="CheckFailedException" />.</summary>
internal static class Check
{
    /// <summary>Fails unless <paramref name="condition" /> is true.</summary>
    public static void That(bool condition, string message)
    {
        if (!condition) throw new CheckFailedException(message);
    }

    /// <summary>Fails unless the values are equal.</summary>
    public static void Equal<T>(T expected, T actual, string what)
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
            throw new CheckFailedException($"{what}: expected <{expected}> but was <{actual}>.");
    }

    /// <summary>Fails unless two byte sequences are identical.</summary>
    public static void SequenceEqual(ReadOnlySpan<byte> expected, ReadOnlySpan<byte> actual, string what)
    {
        if (!expected.SequenceEqual(actual)) throw new CheckFailedException($"{what}: byte sequences differ.");
    }
}
