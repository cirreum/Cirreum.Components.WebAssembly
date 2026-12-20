# Backlog

Deferred work for **Cirreum.Components.WebAssembly**. Items here are tracked but not yet ready
to ship — either because the cost outweighs the benefit in isolation, or
because they're waiting on a forcing function (a related change, a consumer
upgrade, a coordinated multi-repo rollout).

## How this file works

- Each item is a `###` heading so it can be linked to and parsed.
- Each item declares **`SemVer:`** (`Patch` | `Minor` | `Major` | `Unspecified`),
  **`Trigger:`** (the human-readable condition that will make it ready), and
  **`Noted:`** (the date the item was added). Write them one per line, with or
  without a leading `- ` bullet — both parse:

  ```markdown
  ### A short imperative title

  **SemVer:** Patch
  **Trigger:** What will make this ready.
  **Noted:** 2026-01-01

  What the work is and why it was deferred.
  ```
- The Cirreum DevOps release scripts (`PatchRelease`, `MinorRelease`,
  `MajorRelease`) surface items at-or-below the requested bump level so the
  operator can decide whether to fold them in before tagging.
- Items that ship: move from this file to `docs/CHANGELOG.md` under
  `[Unreleased]`. Items that grow into design discussions: promote to an ADR.

- **File cross-repo work in the repo where it *starts*** — the lowest layer in the
  chain — not only where the symptom is felt. Releases climb bottom-up, so an item
  filed only at the top surfaces after every rung it depends on has already shipped.

## Queued

### Correct the DataGrid enum and number column filters

**SemVer:** Major (part of 3.0)
**Trigger:** The filter step of the DataGrid work, see the next item.
**Noted:** 2026-12-19

- A nullable enum column offers "Is null" and "Is not null", and both throw when applied:
  `DataGridColumnFilterEnum.GetFilter` passes the selected value even when the operator takes none. Pass `null` when
  `NumberOfValues` is 0.
- `DataGridColumnFilterNumber` writes a value with the current culture and reads it back as invariant. Under a culture
  with a decimal comma the two do not match. Write it as invariant too.
- A blank number on a column that is not nullable filters by 0. Treat a blank as no filter.
- Sorting by a nested field, such as `Home.City`, throws when the object above it is null: `ExpressionCache` reads the
  path without a null check. (Read from the code, not yet reproduced.)

### Work through the 3.0 review findings

**SemVer:** Major
**Trigger:** The move to .NET 11 on `development/dotnet11`.
**Noted:** 2026-12-20

The review of 2.5.2 found defects across the DataGrid, Tabs, Menu, Dialog, TreeView and others. They are listed, with how
each was found and the order of work, in the `cirreum/DevOps` repository under `docs/design/Net11/05-COMPONENTS.md`. All of
them go into 3.0, none into a 2.x patch. The DataGrid is done one step at a time.
