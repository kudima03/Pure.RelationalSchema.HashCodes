using System.Collections;
using System.Security.Cryptography;
using Pure.HashCodes.Abstractions;
using Pure.Primitives.Bool;
using Pure.RelationalSchema.Abstractions.Column;
using Pure.RelationalSchema.Abstractions.ForeignKey;
using Pure.RelationalSchema.Abstractions.Index;
using Pure.RelationalSchema.Abstractions.Table;
using Pure.RelationalSchema.ColumnType;
using Pure.RelationalSchema.Random;
using String = Pure.Primitives.String.String;

namespace Pure.RelationalSchema.HashCodes.Tests;

using Column = Column.Column;
using ForeignKey = ForeignKey.ForeignKey;
using Index = Index.Index;
using Table = Table.Table;

public sealed record ForeignKeyHashTests
{
    private readonly byte[] _typePrefix =
    [
        196,
        165,
        151,
        1,
        153,
        27,
        106,
        112,
        143,
        29,
        159,
        81,
        46,
        52,
        46,
        148,
    ];

    [Fact]
    public void EnumeratesAsUntyped()
    {
        IForeignKey randomForeignKey = new RandomForeignKey();

        using IEnumerator<byte> expectedHash = SHA256
            .HashData(
                [
                    .. _typePrefix,
                    .. new TableHash(randomForeignKey.ReferencingTable),
                    .. new OrderedColumnsHash(randomForeignKey.ReferencingColumns),
                    .. new TableHash(randomForeignKey.ReferencedTable),
                    .. new OrderedColumnsHash(randomForeignKey.ReferencedColumns),
                ]
            )
            .AsEnumerable()
            .GetEnumerator();

        IEnumerable actualHash = new ForeignKeyHash(randomForeignKey);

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
        IForeignKey randomForeignKey = new RandomForeignKey();

        IEnumerable<byte> expectedHash = SHA256.HashData(
            [
                .. _typePrefix,
                .. new TableHash(randomForeignKey.ReferencingTable),
                .. new OrderedColumnsHash(randomForeignKey.ReferencingColumns),
                .. new TableHash(randomForeignKey.ReferencedTable),
                .. new OrderedColumnsHash(randomForeignKey.ReferencedColumns),
            ]
        );

        Assert.Equal(expectedHash, new ForeignKeyHash(randomForeignKey));
    }

    [Fact]
    public void ProducesCorrectHashWithTablesAndColumns()
    {
        IForeignKey fk = new RandomForeignKey();

        ITable referencingTable = fk.ReferencingTable;
        ITable referencedTable = fk.ReferencedTable;
        IEnumerable<IColumn> referencingColumns = fk.ReferencingColumns;
        IEnumerable<IColumn> referencedColumns = fk.ReferencedColumns;

        ForeignKeyHash expected = new ForeignKeyHash(fk);

        ForeignKeyHash actual = new ForeignKeyHash(
            referencingTable,
            referencingColumns,
            referencedTable,
            referencedColumns
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProducesCorrectHashWithTableHashAndColumns()
    {
        IForeignKey fk = new RandomForeignKey();

        TableHash referencingTableHash = new TableHash(fk.ReferencingTable);
        ITable referencedTable = fk.ReferencedTable;
        IEnumerable<IColumn> referencingColumns = fk.ReferencingColumns;
        IEnumerable<IColumn> referencedColumns = fk.ReferencedColumns;

        ForeignKeyHash expected = new ForeignKeyHash(fk);
        ForeignKeyHash actual = new ForeignKeyHash(
            referencingTableHash,
            referencingColumns,
            referencedTable,
            referencedColumns
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProducesCorrectHashWithTableAndColumnsHash()
    {
        IForeignKey fk = new RandomForeignKey();

        ITable referencingTable = fk.ReferencingTable;
        IDeterminedHash referencingColumnsHash = new OrderedColumnsHash(
            fk.ReferencingColumns
        );
        ITable referencedTable = fk.ReferencedTable;
        IEnumerable<IColumn> referencedColumns = fk.ReferencedColumns;

        ForeignKeyHash expected = new ForeignKeyHash(fk);
        ForeignKeyHash actual = new ForeignKeyHash(
            referencingTable,
            referencingColumnsHash,
            referencedTable,
            referencedColumns
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProducesCorrectHashWithTableAndReferencedTableHash()
    {
        IForeignKey fk = new RandomForeignKey();

        ITable referencingTable = fk.ReferencingTable;
        IEnumerable<IColumn> referencingColumns = fk.ReferencingColumns;
        TableHash referencedTableHash = new TableHash(fk.ReferencedTable);
        IEnumerable<IColumn> referencedColumns = fk.ReferencedColumns;

        ForeignKeyHash expected = new ForeignKeyHash(fk);
        ForeignKeyHash actual = new ForeignKeyHash(
            referencingTable,
            referencingColumns,
            referencedTableHash,
            referencedColumns
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProducesCorrectHashWithReferencedColumnsHash()
    {
        IForeignKey fk = new RandomForeignKey();

        ITable referencingTable = fk.ReferencingTable;
        IEnumerable<IColumn> referencingColumns = fk.ReferencingColumns;
        ITable referencedTable = fk.ReferencedTable;
        IDeterminedHash referencedColumnsHash = new OrderedColumnsHash(
            fk.ReferencedColumns
        );

        ForeignKeyHash expected = new ForeignKeyHash(fk);
        ForeignKeyHash actual = new ForeignKeyHash(
            referencingTable,
            referencingColumns,
            referencedTable,
            referencedColumnsHash
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProducesCorrectHashWithTableHashAndReferencedColumnsHash()
    {
        IForeignKey fk = new RandomForeignKey();

        TableHash referencingTableHash = new TableHash(fk.ReferencingTable);
        IEnumerable<IColumn> referencingColumns = fk.ReferencingColumns;
        ITable referencedTable = fk.ReferencedTable;
        IDeterminedHash referencedColumnsHash = new OrderedColumnsHash(
            fk.ReferencedColumns
        );

        ForeignKeyHash expected = new ForeignKeyHash(fk);
        ForeignKeyHash actual = new ForeignKeyHash(
            referencingTableHash,
            referencingColumns,
            referencedTable,
            referencedColumnsHash
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProducesCorrectHashWithTableAndColumnsHashAndReferencedTable()
    {
        IForeignKey fk = new RandomForeignKey();

        IDeterminedHash referencingTableHash = new TableHash(fk.ReferencingTable);
        IDeterminedHash referencingColumnsHash = new OrderedColumnsHash(
            fk.ReferencingColumns
        );
        ITable referencedTable = fk.ReferencedTable;
        IEnumerable<IColumn> referencedColumns = fk.ReferencedColumns;

        ForeignKeyHash expected = new ForeignKeyHash(fk);
        ForeignKeyHash actual = new ForeignKeyHash(
            referencingTableHash,
            referencingColumnsHash,
            referencedTable,
            referencedColumns
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProducesCorrectHashWithTableAndColumnsHashAndReferencedColumnsHash()
    {
        IForeignKey fk = new RandomForeignKey();

        ITable referencingTable = fk.ReferencingTable;
        IDeterminedHash referencingColumnsHash = new OrderedColumnsHash(
            fk.ReferencingColumns
        );
        ITable referencedTable = fk.ReferencedTable;
        IDeterminedHash referencedColumnsHash = new OrderedColumnsHash(
            fk.ReferencedColumns
        );

        ForeignKeyHash expected = new ForeignKeyHash(fk);
        ForeignKeyHash actual = new ForeignKeyHash(
            referencingTable,
            referencingColumnsHash,
            referencedTable,
            referencedColumnsHash
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProducesCorrectHashReferencingTableHashAndReferencedTableHash()
    {
        IForeignKey fk = new RandomForeignKey();

        IDeterminedHash referencingTableHash = new TableHash(fk.ReferencingTable);
        IEnumerable<IColumn> referencingColumns = fk.ReferencingColumns;
        IDeterminedHash referencedTableHash = new TableHash(fk.ReferencedTable);
        IEnumerable<IColumn> referencedColumns = fk.ReferencedColumns;

        ForeignKeyHash expected = new ForeignKeyHash(fk);
        ForeignKeyHash actual = new ForeignKeyHash(
            referencingTableHash,
            referencingColumns,
            referencedTableHash,
            referencedColumns
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProducesCorrectHashTableAndColumnsHashAndReferencedTableHash()
    {
        IForeignKey fk = new RandomForeignKey();

        ITable referencingTable = fk.ReferencingTable;
        IDeterminedHash referencingColumnsHash = new OrderedColumnsHash(
            fk.ReferencingColumns
        );
        IDeterminedHash referencedTableHash = new TableHash(fk.ReferencedTable);
        IEnumerable<IColumn> referencedColumns = fk.ReferencedColumns;

        ForeignKeyHash expected = new ForeignKeyHash(fk);
        ForeignKeyHash actual = new ForeignKeyHash(
            referencingTable,
            referencingColumnsHash,
            referencedTableHash,
            referencedColumns
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProducesCorrectHashTableAndColumnsHashAndReferencedHashes()
    {
        IForeignKey fk = new RandomForeignKey();

        ITable referencingTable = fk.ReferencingTable;
        IEnumerable<IColumn> referencingColumns = fk.ReferencingColumns;
        IDeterminedHash referencedTableHash = new TableHash(fk.ReferencedTable);
        IDeterminedHash referencedColumnsHash = new OrderedColumnsHash(
            fk.ReferencedColumns
        );

        ForeignKeyHash expected = new ForeignKeyHash(fk);
        ForeignKeyHash actual = new ForeignKeyHash(
            referencingTable,
            referencingColumns,
            referencedTableHash,
            referencedColumnsHash
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProducesCorrectHashWithReferencingHashesAndReferencedColumns()
    {
        IForeignKey fk = new RandomForeignKey();

        IDeterminedHash referencingTableHash = new TableHash(fk.ReferencingTable);
        IDeterminedHash referencingColumnsHash = new OrderedColumnsHash(
            fk.ReferencingColumns
        );
        IDeterminedHash referencedTableHash = new TableHash(fk.ReferencedTable);
        IEnumerable<IColumn> referencedColumns = fk.ReferencedColumns;

        ForeignKeyHash expected = new ForeignKeyHash(fk);
        ForeignKeyHash actual = new ForeignKeyHash(
            referencingTableHash,
            referencingColumnsHash,
            referencedTableHash,
            referencedColumns
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProducesCorrectHashWithReferencingHashesAndReferencedTableAndColumnsHash()
    {
        IForeignKey fk = new RandomForeignKey();

        IDeterminedHash referencingTableHash = new TableHash(fk.ReferencingTable);
        IDeterminedHash referencingColumnsHash = new OrderedColumnsHash(
            fk.ReferencingColumns
        );
        ITable referencedTable = fk.ReferencedTable;
        IDeterminedHash referencedColumnsHash = new OrderedColumnsHash(
            fk.ReferencedColumns
        );

        ForeignKeyHash expected = new ForeignKeyHash(fk);
        ForeignKeyHash actual = new ForeignKeyHash(
            referencingTableHash,
            referencingColumnsHash,
            referencedTable,
            referencedColumnsHash
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProducesCorrectHashWithReferencingTableHashAndColumnsAndReferencedHashes()
    {
        IForeignKey fk = new RandomForeignKey();

        IDeterminedHash referencingTableHash = new TableHash(fk.ReferencingTable);
        IEnumerable<IColumn> referencingColumns = fk.ReferencingColumns;
        IDeterminedHash referencedTableHash = new TableHash(fk.ReferencedTable);
        IDeterminedHash referencedColumnsHash = new OrderedColumnsHash(
            fk.ReferencedColumns
        );

        ForeignKeyHash expected = new ForeignKeyHash(fk);
        ForeignKeyHash actual = new ForeignKeyHash(
            referencingTableHash,
            referencingColumns,
            referencedTableHash,
            referencedColumnsHash
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProducesCorrectHashWithTableAndColumnsHashAndReferencedTableHashAndColumnsHash()
    {
        IForeignKey fk = new RandomForeignKey();

        ITable referencingTable = fk.ReferencingTable;
        IDeterminedHash referencingColumnsHash = new OrderedColumnsHash(
            fk.ReferencingColumns
        );
        IDeterminedHash referencedTableHash = new TableHash(fk.ReferencedTable);
        IDeterminedHash referencedColumnsHash = new OrderedColumnsHash(
            fk.ReferencedColumns
        );

        ForeignKeyHash expected = new ForeignKeyHash(fk);
        ForeignKeyHash actual = new ForeignKeyHash(
            referencingTable,
            referencingColumnsHash,
            referencedTableHash,
            referencedColumnsHash
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProducesCorrectHashWithAllHashes()
    {
        IForeignKey fk = new RandomForeignKey();

        IDeterminedHash referencingTableHash = new TableHash(fk.ReferencingTable);
        IDeterminedHash referencingColumnsHash = new OrderedColumnsHash(
            fk.ReferencingColumns
        );
        IDeterminedHash referencedTableHash = new TableHash(fk.ReferencedTable);
        IDeterminedHash referencedColumnsHash = new OrderedColumnsHash(
            fk.ReferencedColumns
        );

        ForeignKeyHash expected = new ForeignKeyHash(fk);
        ForeignKeyHash actual = new ForeignKeyHash(
            referencingTableHash,
            referencingColumnsHash,
            referencedTableHash,
            referencedColumnsHash
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void Determined()
    {
        IReadOnlyCollection<IColumn> columns =
        [
            new Column(new String("asd"), new DateColumnType()),
            new Column(new String("qwe"), new TimeColumnType()),
            new Column(new String("asd"), new UShortColumnType()),
            new Column(new String("zxc"), new LongColumnType()),
            new Column(new String("tyu"), new IntColumnType()),
        ];

        IReadOnlyCollection<IIndex> indexes =
        [
            new Index(new True(), columns.Take(2)),
            new Index(new True(), columns.Skip(2).Take(2)),
        ];

        ITable referencingTable = new Table(
            new String("Sample name"),
            columns.Take(2),
            indexes.Take(1)
        );
        ITable referencedTable = new Table(
            new String("Sample name1"),
            columns.Skip(2).Take(2),
            indexes.Skip(1).Take(1)
        );

        IForeignKey foreignKey = new ForeignKey(
            referencingTable,
            [referencingTable.Columns.First()],
            referencedTable,
            [referencedTable.Columns.First()]
        );

        Assert.Equal(
            "43FF043944F9AAAF1D4B983453C0182A4F43778F8B70C54CE4B3C908D48E094F",
            Convert.ToHexString(new ForeignKeyHash(foreignKey).ToArray())
        );
    }

    [Fact]
    public void DeterminedOnEmptyColumns()
    {
        IReadOnlyCollection<IColumn> columns =
        [
            new Column(new String("asd"), new DateColumnType()),
            new Column(new String("qwe"), new TimeColumnType()),
            new Column(new String("asd"), new UShortColumnType()),
            new Column(new String("zxc"), new LongColumnType()),
            new Column(new String("tyu"), new IntColumnType()),
        ];

        IReadOnlyCollection<IIndex> indexes =
        [
            new Index(new True(), columns.Take(2)),
            new Index(new True(), columns.Skip(2).Take(2)),
        ];

        ITable referencingTable = new Table(
            new String("Sample name"),
            columns.Take(2),
            indexes.Take(1)
        );
        ITable referencedTable = new Table(
            new String("Sample name1"),
            columns.Skip(2).Take(2),
            indexes.Skip(1).Take(1)
        );

        IForeignKey foreignKey = new ForeignKey(
            referencingTable,
            [],
            referencedTable,
            []
        );

        Assert.Equal(
            "0CFE92633AF7422341320C00B1A956533FFE71BCDD5C717D16109E581E4D9B43",
            Convert.ToHexString(new ForeignKeyHash(foreignKey).ToArray())
        );
    }

    [Fact]
    public void ReferencingColumnsOrderMatters()
    {
        IReadOnlyCollection<IColumn> columns = PairedColumns();
        ITable referencing = new Table(new String("a"), columns.Take(2), []);
        ITable referenced = new Table(new String("b"), columns.Skip(2), []);

        Assert.False(
            new ForeignKeyHash(
                referencing,
                columns.Take(2),
                referenced,
                columns.Skip(2)
            ).SequenceEqual(
                new ForeignKeyHash(
                    referencing,
                    columns.Take(2).Reverse(),
                    referenced,
                    columns.Skip(2)
                )
            )
        );
    }

    [Fact]
    public void ReferencedColumnsOrderMatters()
    {
        IReadOnlyCollection<IColumn> columns = PairedColumns();
        ITable referencing = new Table(new String("a"), columns.Take(2), []);
        ITable referenced = new Table(new String("b"), columns.Skip(2), []);

        Assert.False(
            new ForeignKeyHash(
                referencing,
                columns.Take(2),
                referenced,
                columns.Skip(2)
            ).SequenceEqual(
                new ForeignKeyHash(
                    referencing,
                    columns.Take(2),
                    referenced,
                    columns.Skip(2).Reverse()
                )
            )
        );
    }

    [Fact]
    public void ThrowsExceptionOnEquals()
    {
        IForeignKey foreignKey = new RandomForeignKey();

        _ = Assert.Throws<NotSupportedException>(() =>
            new ForeignKeyHash(foreignKey).Equals(new ForeignKeyHash(foreignKey))
        );
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new ForeignKeyHash(new RandomForeignKey()).Equals(new object())
        );
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new ForeignKeyHash(new RandomForeignKey()).GetHashCode()
        );
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new ForeignKeyHash(new RandomForeignKey()).ToString()
        );
    }

    private static IReadOnlyCollection<IColumn> PairedColumns()
    {
        return
        [
            new Column(new String("a1"), new IntColumnType()),
            new Column(new String("a2"), new IntColumnType()),
            new Column(new String("b1"), new IntColumnType()),
            new Column(new String("b2"), new IntColumnType()),
        ];
    }
}
