// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Translation.Helpers;

/// <summary>Scaled dot-product multi-head attention with separate query/key/value/output projections.</summary>
internal sealed class MultiHeadAttention(
    LinearLayer queryProjection,
    LinearLayer keyProjection,
    LinearLayer valueProjection,
    LinearLayer outputProjection,
    int headCount)
{
    private int ModelDimension => queryProjection.OutputFeatures;

    private int HeadDimension => ModelDimension / headCount;

    /// <summary>Projects rows into keys.</summary>
    public float[] ProjectKeys(float[] input, int rowCount)
    {
        return keyProjection.Forward(input, rowCount);
    }

    /// <summary>Projects rows into values.</summary>
    public float[] ProjectValues(float[] input, int rowCount)
    {
        return valueProjection.Forward(input, rowCount);
    }

    /// <summary>
    ///     Attends every query row to the first <paramref name="keyRowCount" /> rows of the given keys/values and returns
    ///     the output projection. Queries are scaled by 1/√headDimension, as in Marian/BART.
    /// </summary>
    public float[] Forward(float[] queryInput, int queryRowCount, float[] keys, float[] values, int keyRowCount)
    {
        var queries = queryProjection.Forward(queryInput, queryRowCount);
        var scale = 1f / MathF.Sqrt(HeadDimension);
        for (var index = 0; index < queries.Length; index++) queries[index] *= scale;

        var context = new float[queryRowCount * ModelDimension];
        for (var head = 0; head < headCount; head++)
        {
            for (var queryRow = 0; queryRow < queryRowCount; queryRow++)
                AttendSingleHead(queries, keys, values, keyRowCount, head, queryRow, context);
        }

        return outputProjection.Forward(context, queryRowCount);
    }

    private void AttendSingleHead(float[] queries, float[] keys, float[] values, int keyRowCount, int head,
        int queryRow, float[] context)
    {
        var headOffset = head * HeadDimension;
        var query = queries.AsSpan(queryRow * ModelDimension + headOffset, HeadDimension);
        var weights = new float[keyRowCount];
        for (var keyRow = 0; keyRow < keyRowCount; keyRow++)
            weights[keyRow] = VectorMath.Dot(query, keys.AsSpan(keyRow * ModelDimension + headOffset, HeadDimension));

        VectorMath.SoftmaxInPlace(weights);

        var output = context.AsSpan(queryRow * ModelDimension + headOffset, HeadDimension);
        for (var keyRow = 0; keyRow < keyRowCount; keyRow++)
        {
            VectorMath.AddScaledInPlace(output, values.AsSpan(keyRow * ModelDimension + headOffset, HeadDimension),
                weights[keyRow]);
        }
    }
}
