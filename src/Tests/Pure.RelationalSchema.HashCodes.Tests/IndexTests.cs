using System.Collections;
using System.Security.Cryptography;
using Pure.HashCodes;
using Pure.HashCodes.Abstractions;
using Pure.Primitives.Abstractions.Bool;
using Pure.Primitives.Bool;
using Pure.RelationalSchema.Abstractions.Column;
using Pure.RelationalSchema.Abstractions.Index;
using Pure.RelationalSchema.ColumnType;
using Pure.RelationalSchema.Random;
using String = Pure.Primitives.String.String;

namespace Pure.RelationalSchema.HashCodes.Tests;

using Column = Column.Column;
using Index = Index.Index;

public sealed record IndexTests
{
    private readonly byte[] _typePrefix =
    [
        142,
        165,
        151,
        1,
        117,
        182,
        22,
        125,
        191,
        1,
        173,
        241,
        145,
        57,
        67,
        244,
    ];

    [Fact]
    public void EnumeratesAsUntyped()
    {
        IIndex randomIndex = new RandomIndex();

        using IEnumerator<byte> expectedHash = SHA256
            .HashData(
                [
                    .. _typePrefix,
                    .. new DeterminedHash(randomIndex.IsUnique),
                    .. new OrderedColumnsHash(randomIndex.Columns),
                ]
            )
            .AsEnumerable()
            .GetEnumerator();

        IEnumerable actualHash = new IndexHash(randomIndex);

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
        IIndex randomIndex = new RandomIndex();

        IEnumerable<byte> expectedHash = SHA256.HashData(
            [
                .. _typePrefix,
                .. new DeterminedHash(randomIndex.IsUnique),
                .. new OrderedColumnsHash(randomIndex.Columns),
            ]
        );

        Assert.Equal(expectedHash, new IndexHash(randomIndex));
    }

    [Fact]
    public void ColumnsOrderMatters()
    {
        IReadOnlyCollection<IColumn> columns =
        [
            new Column(new String("asd"), new DateColumnType()),
            new Column(new String("qwe"), new TimeColumnType()),
        ];

        Assert.False(
            new IndexHash(new Index(new True(), columns)).SequenceEqual(
                new IndexHash(new Index(new True(), columns.Reverse()))
            )
        );
    }

    [Fact]
    public void RepeatedColumnProducesDifferentHash()
    {
        IColumn column = new Column(new String("asd"), new DateColumnType());

        Assert.False(
            new IndexHash(new Index(new True(), [column])).SequenceEqual(
                new IndexHash(new Index(new True(), [column, column]))
            )
        );
    }

    [Fact]
    public void ProduceCorrectHashFromIsUniqueAndColumns()
    {
        IIndex index = new RandomIndex();

        IBool isUnique = index.IsUnique;
        IEnumerable<IColumn> columns = index.Columns;

        IndexHash expected = new IndexHash(index);
        IndexHash actual = new IndexHash(isUnique, columns);

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIsUniqueHashAndColumns()
    {
        IIndex index = new RandomIndex();

        IBool isUnique = index.IsUnique;
        IEnumerable<IColumn> columns = index.Columns;

        IDeterminedHash isUniqueHash = new DeterminedHash(isUnique);

        IndexHash expected = new IndexHash(index);
        IndexHash actual = new IndexHash(isUniqueHash, columns);

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIsUniqueAndColumnsHash()
    {
        IIndex index = new RandomIndex();

        IBool isUnique = index.IsUnique;
        IEnumerable<IColumn> columns = index.Columns;

        IDeterminedHash columnsHash = new OrderedColumnsHash(columns);

        IndexHash expected = new IndexHash(index);
        IndexHash actual = new IndexHash(isUnique, columnsHash);

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromHashes()
    {
        IIndex index = new RandomIndex();

        IBool isUnique = index.IsUnique;
        IEnumerable<IColumn> columns = index.Columns;

        IDeterminedHash isUniqueHash = new DeterminedHash(isUnique);
        IDeterminedHash columnsHash = new OrderedColumnsHash(columns);

        IndexHash expected = new IndexHash(index);
        IndexHash actual = new IndexHash(isUniqueHash, columnsHash);

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void Determined()
    {
        IBool uniqueness = new False();

        IReadOnlyCollection<IColumn> columns =
        [
            new Column(new String("asd"), new DateColumnType()),
            new Column(new String("qwe"), new TimeColumnType()),
            new Column(new String("asd"), new UShortColumnType()),
            new Column(new String("zxc"), new LongColumnType()),
            new Column(new String("tyu"), new IntColumnType()),
        ];

        Assert.Equal(
            "D88D2E55733D08FA2EB26828B89D64F0E636196AE5F3139A22D3E5BA57024045",
            Convert.ToHexString(new IndexHash(new Index(uniqueness, columns)).ToArray())
        );
    }

    [Fact]
    public void DeterminedOnEmptyColumns()
    {
        IBool uniqueness = new True();
        IReadOnlyCollection<IColumn> columns = [];

        IEnumerable<byte> expectedHash = SHA256.HashData(
            [
                .. _typePrefix,
                .. new DeterminedHash(uniqueness),
                .. new OrderedColumnsHash(columns),
            ]
        );

        Assert.Equal(expectedHash, new IndexHash(new Index(uniqueness, columns)));
    }

    [Fact]
    public void ThrowsExceptionOnEquals()
    {
        IIndex index = new RandomIndex();

        _ = Assert.Throws<NotSupportedException>(() =>
            new IndexHash(index).Equals(new IndexHash(index))
        );
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new IndexHash(new RandomIndex()).Equals(new object())
        );
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new IndexHash(new RandomIndex()).GetHashCode()
        );
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new IndexHash(new RandomIndex()).ToString()
        );
    }
}
