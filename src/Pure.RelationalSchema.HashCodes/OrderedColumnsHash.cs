using System.Collections;
using Pure.HashCodes;
using Pure.HashCodes.Abstractions;
using Pure.RelationalSchema.Abstractions.Column;

namespace Pure.RelationalSchema.HashCodes;

/// <summary>
/// Order-dependent hash of a column list: a fixed 16-byte type prefix followed by
/// the 32-byte hash of each column in list order. Reordering the columns changes
/// the hash. Used for the columns of an index and for each side of a foreign key.
/// </summary>
public sealed record OrderedColumnsHash : IDeterminedHash
{
    private static readonly byte[] TypePrefix =
    [
        47,
        89,
        106,
        174,
        61,
        116,
        210,
        95,
        186,
        79,
        253,
        186,
        195,
        18,
        149,
        39,
    ];

    private readonly IEnumerable<IDeterminedHash> _columnHashes;

    public OrderedColumnsHash(IEnumerable<IColumn> columns)
        : this(columns.Select(c => new ColumnHash(c))) { }

    /// <param name="columnHashes">
    /// The <see cref="ColumnHash"/> of each column, in column order.
    /// </param>
    public OrderedColumnsHash(IEnumerable<IDeterminedHash> columnHashes)
    {
        _columnHashes = columnHashes;
    }

    public IEnumerator<byte> GetEnumerator()
    {
        return new DeterminedHash(
            TypePrefix.Concat(_columnHashes.SelectMany(c => c))
        ).GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public bool Equals(OrderedColumnsHash? other)
    {
        throw new NotSupportedException();
    }

    public override int GetHashCode()
    {
        throw new NotSupportedException();
    }

    public override string ToString()
    {
        throw new NotSupportedException();
    }
}
