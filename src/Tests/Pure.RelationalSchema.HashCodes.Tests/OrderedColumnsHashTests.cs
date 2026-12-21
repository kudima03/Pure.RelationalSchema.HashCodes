using System.Collections;
using System.Security.Cryptography;
using Pure.HashCodes;
using Pure.HashCodes.Abstractions;
using Pure.RelationalSchema.Abstractions.Column;
using Pure.RelationalSchema.ColumnType;
using String = Pure.Primitives.String.String;

namespace Pure.RelationalSchema.HashCodes.Tests;

using Column = Column.Column;

public sealed record OrderedColumnsHashTests
{
    private readonly byte[] _typePrefix =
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

    private readonly IReadOnlyCollection<IColumn> _columns =
    [
        new Column(new String("asd"), new DateColumnType()),
        new Column(new String("qwe"), new TimeColumnType()),
        new Column(new String("zxc"), new LongColumnType()),
    ];

    [Fact]
    public void EnumeratesAsUntyped()
    {
        using IEnumerator<byte> expectedHash = SHA256
            .HashData(
                [.. _typePrefix, .. _columns.SelectMany(c => new ColumnHash(c))]
            )
            .AsEnumerable()
            .GetEnumerator();

        IEnumerable actualHash = new OrderedColumnsHash(_columns);

        bool equal = true;

        foreach (object item in actualHash)
        {
            _ = expectedHash.MoveNext();
            if ((byte)item != expectedHash.Current)
            {
                equal = false;
                break;
            }
        }

        Assert.True(equal);
    }

    [Fact]
    public void CorrectComputingSteps()
    {
        IEnumerable<byte> expectedHash = SHA256.HashData(
            [.. _typePrefix, .. _columns.SelectMany(c => new ColumnHash(c))]
        );

        Assert.Equal(expectedHash, new OrderedColumnsHash(_columns));
    }

    [Fact]
    public void ProduceCorrectHashFromColumnHashes()
    {
        IEnumerable<IDeterminedHash> columnHashes = _columns.Select(c =>
            new ColumnHash(c)
        );

        Assert.True(
            new OrderedColumnsHash(_columns).SequenceEqual(
                new OrderedColumnsHash(columnHashes)
            )
        );
    }

    [Fact]
    public void ColumnsOrderMatters()
    {
        Assert.False(
            new OrderedColumnsHash(_columns).SequenceEqual(
                new OrderedColumnsHash(_columns.Reverse())
            )
        );
    }

    [Fact]
    public void DifferentlySplitNamesProduceDifferentHashes()
    {
        IEnumerable<IColumn> first =
        [
            new Column(new String("ab"), new IntColumnType()),
            new Column(new String("c"), new IntColumnType()),
        ];

        IEnumerable<IColumn> second =
        [
            new Column(new String("a"), new IntColumnType()),
            new Column(new String("bc"), new IntColumnType()),
        ];

        Assert.False(
            new OrderedColumnsHash(first).SequenceEqual(new OrderedColumnsHash(second))
        );
    }

    [Fact]
    public void RepeatedColumnProducesDifferentHash()
    {
        IColumn column = _columns.First();

        Assert.False(
            new OrderedColumnsHash([column]).SequenceEqual(
                new OrderedColumnsHash([column, column])
            )
        );
    }

    [Fact]
    public void EmptyColumnsDifferFromOneColumn()
    {
        IColumn column = _columns.First();

        Assert.False(
            new OrderedColumnsHash(Array.Empty<IColumn>()).SequenceEqual(
                new OrderedColumnsHash([column])
            )
        );
    }

    [Fact]
    public void OneColumnDiffersFromRawBytesOfItsHash()
    {
        IColumn column = _columns.First();

        Assert.False(
            new OrderedColumnsHash([column]).SequenceEqual(
                new DeterminedHash(new ColumnHash(column).ToArray())
            )
        );
    }

    [Fact]
    public void DiffersFromUnorderedAggregate()
    {
        Assert.False(
            new OrderedColumnsHash(_columns).SequenceEqual(
                new DeterminedHash(_columns.Select(c => new ColumnHash(c)))
            )
        );
    }

    [Fact]
    public void DeterminedOnEmptyColumns()
    {
        Assert.Equal(
            SHA256.HashData(_typePrefix),
            new OrderedColumnsHash(Array.Empty<IColumn>())
        );
    }

    [Fact]
    public void Determined()
    {
        Assert.Equal(
            "F7FA48DEE639268B89EC9C4C631B929492A2B8E21F355458F6B0CD6481B66552",
            Convert.ToHexString(new OrderedColumnsHash(_columns).ToArray())
        );
    }

    [Fact]
    public void ThrowsExceptionOnEquals()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new OrderedColumnsHash(_columns).Equals(new OrderedColumnsHash(_columns))
        );
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new OrderedColumnsHash(_columns).Equals(new object())
        );
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new OrderedColumnsHash(_columns).GetHashCode()
        );
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new OrderedColumnsHash(_columns).ToString()
        );
    }
}
