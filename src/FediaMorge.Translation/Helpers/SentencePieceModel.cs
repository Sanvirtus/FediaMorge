// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Translation.Helpers;

/// <summary>The parts of a SentencePiece <c>.spm</c> model (ModelProto) needed for unigram segmentation.</summary>
internal sealed class SentencePieceModel
{
    // ModelProto fields.
    private const int PiecesField = 1;
    private const int NormalizerSpecField = 3;

    // SentencePiece (piece entry) fields.
    private const int PieceTextField = 1;
    private const int PieceScoreField = 2;
    private const int PieceTypeField = 3;

    // NormalizerSpec fields.
    private const int CharacterMapField = 2;
    private const int AddDummyPrefixField = 3;
    private const int RemoveExtraWhitespacesField = 4;

    /// <summary>Score of every segmentable piece (normal and user-defined).</summary>
    public Dictionary<string, float> PieceScores { get; } = new(StringComparer.Ordinal);

    /// <summary>Every piece in file order, control pieces included; the index is the piece's own id.</summary>
    public List<string> Pieces { get; } = [];

    /// <summary>The model's character rules, or null when it has none.</summary>
    public CharacterNormalizer? Normalizer { get; private set; }

    /// <summary>Length (in UTF-16 units) of the longest piece; bounds the Viterbi search window.</summary>
    public int LongestPieceLength { get; private set; } = 1;

    /// <summary>Lowest piece score; unknown characters are scored below it.</summary>
    public float LowestScore { get; private set; }

    /// <summary>Prepend "▁" so the first word is treated like every other word.</summary>
    public bool AddDummyPrefix { get; private set; } = true;

    /// <summary>Trim and collapse runs of whitespace before segmenting.</summary>
    public bool RemoveExtraWhitespaces { get; private set; } = true;

    /// <summary>Parses a SentencePiece model file.</summary>
    public static async Task<SentencePieceModel> LoadAsync(string path, CancellationToken cancellationToken)
    {
        var bytes = await File.ReadAllBytesAsync(path, cancellationToken).ConfigureAwait(false);
        var model = new SentencePieceModel();
        var reader = new ProtobufReader(bytes);
        while (!reader.IsAtEnd)
        {
            var (field, wireType) = reader.ReadKey();
            if (field == PiecesField && wireType == ProtobufReader.LengthDelimitedWireType)
                model.AddPiece(reader.ReadBytes());
            else if (field == NormalizerSpecField && wireType == ProtobufReader.LengthDelimitedWireType)
                model.ReadNormalizer(reader.ReadBytes());
            else reader.Skip(wireType);
        }

        return model;
    }

    private void AddPiece(ReadOnlyMemory<byte> message)
    {
        var reader = new ProtobufReader(message);
        string? text = null;
        var score = 0f;
        var type = SentencePieceType.Normal;
        while (!reader.IsAtEnd)
        {
            var (field, wireType) = reader.ReadKey();
            if (field == PieceTextField) text = reader.ReadString();
            else if (field == PieceScoreField) score = reader.ReadFloat();
            else if (field == PieceTypeField) type = (SentencePieceType)reader.ReadVarint();
            else reader.Skip(wireType);
        }

        Pieces.Add(text ?? string.Empty);
        if (text is null || type is not (SentencePieceType.Normal or SentencePieceType.UserDefined)) return;
        PieceScores[text] = score;
        LongestPieceLength = Math.Max(LongestPieceLength, text.Length);
        LowestScore = Math.Min(LowestScore, score);
    }

    private void ReadCharacterMap(ReadOnlyMemory<byte> characterMap)
    {
        if (!characterMap.IsEmpty) Normalizer = new CharacterNormalizer(characterMap.Span);
    }

    private void ReadNormalizer(ReadOnlyMemory<byte> message)
    {
        var reader = new ProtobufReader(message);
        while (!reader.IsAtEnd)
        {
            var (field, wireType) = reader.ReadKey();
            if (field == CharacterMapField) ReadCharacterMap(reader.ReadBytes());
            else if (field == AddDummyPrefixField) AddDummyPrefix = reader.ReadVarint() != 0;
            else if (field == RemoveExtraWhitespacesField) RemoveExtraWhitespaces = reader.ReadVarint() != 0;
            else reader.Skip(wireType);
        }
    }
}
