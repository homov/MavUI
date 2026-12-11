# 0001 — Scope of 1.0

- Status: accepted
- Date: 2026-12-11

## Context

MavUI targets Avalonia 12 on `net11.0` and must ship everything Material Design 3 offers, with one
constraint that overrides completeness: the shipped package has to be Native AOT compatible on
desktop.

## Decision

1. The reference specification is **Material Design 3 1.3 stable** plus **Material 3 Expressive**
   components. Expressive is a moving target; before phase M9 starts, its version is pinned in
   `docs/decisions/`.
2. **`DataGrid` is out of 1.0.** `Avalonia.Controls.DataGrid` ships with no AOT guarantee, and a theme
   over a control that cannot be published as native code would break the library-level gate.
   The table scenario is covered by MavUI's own `DataTable` (`DataColumn`, `DataRow`, sorting,
   column resizing, sticky header, virtualization).
3. If `DataGrid` theming is requested later, it becomes an optional package
   `MavUI.Controls.DataGrid` that explicitly documents the AOT limitation. It will not be a
   dependency of `MavUI`.
4. Everything else in the MD3 catalogue (46 controls plus 16 Avalonia overrides) is in scope for
   1.0, delivered in waves `0.5` → `0.7` → `0.9` → `1.0` without reducing the scope per wave.

## Consequences

- Table users get a purpose-built control instead of a themed third-party one; we keep control over
  AOT, virtualization and layout, at the cost of implementing sorting/resizing ourselves.
- The AOT gate (`eng/aot-smoke.ps1`) protects the whole catalogue: any future reflection-based
  dependency surfaces at publish time, not at release time.
