# Changelog

All notable changes to Pure.RelationalSchema.HashCodes are documented here.

Format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

---

## [4.0.0] — 2026-12-21

### Added

- **`OrderedColumnsHash`** — order-dependent hash of a column list: its own
  16-byte type prefix followed by the 32-byte `ColumnHash` of each column in
  list order. Reordering, repeating or removing a column changes the hash.

### Changed

- **Breaking:** `IndexHash` now hashes the index columns in order, and
  `ForeignKeyHash` hashes the referencing and referenced columns each in
  order, both with `OrderedColumnsHash`. An index on `(a, b)` no longer has
  the same hash as one on `(b, a)`, and a composite foreign key whose
  column pairing changes no longer keeps its hash. The hash values of every
  index, every foreign key, every table with at least one index and every
  schema that contains such a table or any foreign key change. PostgreSQL
  object names derived from these hashes change as well; this is handled by
  the one-time rename of Pure.RelationalSchema.Storage.PostgreSQL.Migration
  (kudima03/Pure.RelationalSchema.Storage.PostgreSQL.Migration#31).
- **Breaking:** the `IndexHash` and `ForeignKeyHash` constructors that take a
  pre-computed columns hash now expect an `OrderedColumnsHash`. An
  order-independent `DeterminedHash` of the column hashes, as used before,
  gives a value that differs from the one computed from the columns.
- **Breaking:** updated `Pure.HashCodes` to 3.0.0, which changes how strings
  and aggregates are hashed. Every hash value produced by this package
  changes, so persisted hashes must be recomputed.
- **Breaking:** `Equals` now throws `NotSupportedException` on every hash
  type, as `GetHashCode` and `ToString` already did. Compare hashes byte by
  byte with `SequenceEqual`. This also affects `==` and `!=` between two
  different instances and APIs that call `Equals` internally, such as
  `List<T>.Contains`.

### Fixed

- Composite indexes that differ only in column order no longer share a hash
  (#166).
- Composite foreign keys whose referencing and referenced columns are paired
  differently no longer share a hash (#124).

---

## [3.4.0] — 2026-11-11

### Added

- Added `net11.0` to the library target frameworks. All existing target
  frameworks are kept, so this is non-breaking.

### Changed

- Updated `Pure.HashCodes` to 2.2.0 and `Pure.RelationalSchema.Abstractions`
  to 1.3.0, the releases built for .NET 11.
- The assembly version is now derived from the release tag.
- NuGet trusted publishing is enabled and `README.md` is packed into the
  package.

---

## [3.3.0] — 2026-03-16

### Added

- **`ColumnTypeHash`**, **`ColumnHash`**, **`IndexHash`**, **`TableHash`**,
  **`ForeignKeyHash`**, and **`SchemaHash`** now expose a full ladder of
  constructor overloads: each component of the hashed value (name, columns,
  indexes, tables, foreign keys, referencing/referenced sides, etc.) can be
  supplied either as the underlying domain object(s) or as an already
  computed `IDeterminedHash`. This allows composing a hash from
  partially pre-computed pieces instead of always rebuilding it from the
  full domain graph.
- Package validation enabled (`EnablePackageValidation`) with baseline
  version `3.2.0` to guard against unintentional breaking API changes.

---

## [3.2.0] — 2025-12-06

### Added

- Multi-targeting expanded from `net9.0` only to `net7.0`, `net8.0`,
  `net9.0`, and `net10.0`.

### Changed

- Consolidated onto `Pure.HashCodes` 2.1.0; the separate
  `Pure.HashCodes.Abstractions` and `Microsoft.NET.ILLink.Tasks` package
  references are no longer required.

---

## [3.1.0] — 2025-11-05

- Maintenance release: dependency updates only.

---

## [3.0.0] — 2025-11-04

### Changed

- **Breaking:** Hash composition for collections (a table's columns and
  indexes, a schema's tables and foreign keys) now uses `DeterminedHash`
  from `Pure.HashCodes.Abstractions` instead of `AggregatedHash` from
  `Pure.HashCodes`, changing the computed hash values for any schema,
  table, or foreign key with more than one nested item.

### Added

- Package marked AOT-compatible (`IsAotCompatible`).

---

## [2.0.0] — 2025-09-26

- Promotes the `2.0.0-preview.0.1.0` release to a stable version. No
  further hash-computation changes.

---

## [2.0.0-preview.0.1.0] — 2025-09-26

### Changed

- **Breaking:** `ForeignKeyHash` now hashes `ReferencingColumns` and
  `ReferencedColumns` (multiple columns per side) instead of a single
  `ReferencingColumn`/`ReferencedColumn`, matching the upstream move to
  composite foreign keys. This changes the computed hash for every
  foreign key.

---

## [1.0.0] — 2025-08-25

- Maintenance release: code formatting and dependency updates; no
  behavioral changes.

---

## [0.2.0] — 2025-08-21

- Maintenance release: dependency and build updates.

---

## [0.1.0] — 2025-06-25

### Added

- **`ColumnTypeHash`** — deterministic hash of an `IColumnType`'s name.
- **`ColumnHash`** — deterministic hash of an `IColumn`, combining its
  name and `ColumnTypeHash`.
- **`IndexHash`** — deterministic hash of an `IIndex`, combining its
  uniqueness flag and the hashes of its columns.
- **`TableHash`** — deterministic hash of an `ITable`, combining its
  name, column hashes, and index hashes.
- **`ForeignKeyHash`** — deterministic hash of an `IForeignKey`,
  combining the referencing and referenced table and column hashes.
- **`SchemaHash`** — deterministic hash of an `ISchema`, combining its
  name, table hashes, and foreign key hashes.

All hash types implement `IDeterminedHash` from `Pure.HashCodes` and
operate over the `Pure.RelationalSchema.Abstractions` model types.
