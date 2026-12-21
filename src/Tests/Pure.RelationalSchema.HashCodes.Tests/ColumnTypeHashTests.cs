using System.Collections;
using System.Security.Cryptography;
using Pure.HashCodes;
using Pure.HashCodes.Abstractions;
using Pure.RelationalSchema.Abstractions.ColumnType;
using Pure.RelationalSchema.Random;

namespace Pure.RelationalSchema.HashCodes.Tests;

public sealed record ColumnTypeHashTests
{
    private readonly byte[] _typePrefix =
    [
        8,
        157,
        151,
        1,
        149,
        98,
        28,
        119,
        130,
        158,
        187,
        34,
        130,
        255,
        222,
        135,
    ];

    [Fact]
    public void EnumeratesAsUntyped()
    {
        IColumnType randomColumnType = new RandomColumnType();

        using IEnumerator<byte> expectedHash = SHA256
            .HashData([.. _typePrefix, .. new DeterminedHash(randomColumnType.Name)])
            .AsEnumerable()
            .GetEnumerator();

        IEnumerable actualHash = new ColumnTypeHash(randomColumnType);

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
    public void ProduceCorrectHash()
    {
        IColumnType columnType = new RandomColumnType();

        IEnumerable<byte> expectedHash = SHA256.HashData(
            [.. _typePrefix, .. new DeterminedHash(columnType.Name)]
        );

        Assert.Equal(expectedHash, new ColumnTypeHash(columnType));
    }

    [Fact]
    public void ProduceCorrectHashFromName()
    {
        IColumnType columnType = new RandomColumnType();

        Assert.True(
            new ColumnTypeHash(columnType).SequenceEqual(
                new ColumnTypeHash(columnType.Name)
            )
        );
    }

    [Fact]
    public void ProduceCorrectHashFromNameHash()
    {
        IColumnType columnType = new RandomColumnType();

        IDeterminedHash nameHash = new DeterminedHash(columnType.Name);

        Assert.True(
            new ColumnTypeHash(columnType).SequenceEqual(
                new ColumnTypeHash(nameHash)
            )
        );
    }

    [Fact]
    public void ThrowsExceptionOnEquals()
    {
        IColumnType columnType = new RandomColumnType();

        _ = Assert.Throws<NotSupportedException>(() =>
            new ColumnTypeHash(columnType).Equals(new ColumnTypeHash(columnType))
        );
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new ColumnTypeHash(new RandomColumnType()).Equals(new object())
        );
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new ColumnTypeHash(new RandomColumnType()).GetHashCode()
        );
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new ColumnTypeHash(new RandomColumnType()).ToString()
        );
    }
}
