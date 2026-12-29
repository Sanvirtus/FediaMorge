// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.SelfTest.Helpers;
using FediaMorge.Subtitles.Helpers;

namespace FediaMorge.SelfTest.Tests.Subtitles;

/// <summary>Subtitle parsing, writing and translation-layout tests.</summary>
internal static class SubtitleTests
{
    [SelfTest]
    public static void ParsesSrtWithMultilineCuesAndBom()
    {
        const string srt =
            "﻿1\r\n00:00:01,000 --> 00:00:03,500\r\nFirst line\r\nsecond line\r\n\r\n2\r\n00:01:02,250 --> 00:01:04,000\r\n<i>Second cue</i>\r\n";
        var cues = SubtitleParser.Parse(srt, SubtitleFormat.Srt);
        Check.Equal(2, cues.Count, "cue count");
        Check.Equal("First line\nsecond line", cues[0].Text, "multi-line text");
        Check.Equal(new TimeSpan(0, 0, 1, 2, 250), cues[1].Start, "second start");
    }

    [SelfTest]
    public static void ParsesVttWithNotesAndVoiceTags()
    {
        const string vtt =
            "WEBVTT\n\nNOTE a comment\nspanning lines\n\n00:05.000 --> 00:07.000 align:start\n<v Anna>Hi &amp; <i>welcome</i></v>\n";
        var cue = SubtitleParser.Parse(vtt, SubtitleFormat.WebVtt).Single();
        Check.Equal(TimeSpan.FromSeconds(5), cue.Start, "short timestamp");
        Check.Equal("Hi & <i>welcome</i>", cue.Text, "cleaned text");
    }

    [SelfTest]
    public static void ParsesAssDialogueContainingCommas()
    {
        const string ass =
            "[Script Info]\nTitle: x\n\n[Events]\nFormat: Layer, Start, End, Style, Name, MarginL, MarginR, MarginV, Effect, Text\nDialogue: 0,0:00:01.50,0:00:02.00,Default,,0,0,0,,Well, {\\b1}hello{\\b0}\\Nthere\n";
        var cue = SubtitleParser.Parse(ass, SubtitleFormat.Ass).Single();
        Check.Equal(TimeSpan.FromMilliseconds(1500), cue.Start, "centisecond timestamp");
        Check.Equal("Well, <b>hello</b>\nthere", cue.Text, "plain text");
    }

    [SelfTest]
    public static void SrtWriterRoundTripsExactly()
    {
        var cues = new List<SubtitleCue>
            { new(TimeSpan.FromMilliseconds(1001), TimeSpan.FromHours(1.5), "Line one\nLine two") };
        var parsed = SubtitleParser.Parse(SubtitleWriter.ToSrt(cues), SubtitleFormat.Srt);
        Check.Equal(cues[0], parsed.Single(), "round trip");
    }

    [SelfTest]
    public static void DialogueIsTranslatedPerSpeakerAndRestored()
    {
        var prepared = SubtitleTextProcessor.Prepare("<i>- Where are you going?\n- Home.</i>");
        Check.That(prepared.IsDialogue && prepared.IsItalic, "dialogue + italic detected");
        Check.Equal(2, prepared.Segments.Count, "speaker segments");
        var restored = SubtitleTextProcessor.Restore(prepared, ["Wohin gehst du?", "Nach Hause."]);
        Check.Equal("<i>- Wohin gehst du?\n- Nach Hause.</i>", restored, "restored layout");
    }

    [SelfTest]
    public static void WrappedLinesAreJoinedThenRebalanced()
    {
        var prepared = SubtitleTextProcessor.Prepare("This sentence was wrapped\nover two lines.");
        Check.Equal("This sentence was wrapped over two lines.", prepared.Segments.Single(), "joined");
        var wrapped = SubtitleTextProcessor.Wrap("Dieser Satz wurde über zwei Zeilen umbrochen und ist lang.");
        Check.That(wrapped.Split('\n').Length == 2, "two balanced lines");
    }
}
