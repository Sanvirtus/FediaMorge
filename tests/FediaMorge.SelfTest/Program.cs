// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.SelfTest.Helpers;

// Usage: dotnet run --project tests/FediaMorge.SelfTest [name-filter]
// Translation tests need an OPUS-MT model folder in the FEDIAMORGE_TEST_MODEL environment variable.
return await SelfTestRunner.RunAsync(args.FirstOrDefault());
