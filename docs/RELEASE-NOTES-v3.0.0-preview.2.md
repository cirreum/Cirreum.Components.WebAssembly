# Cirreum.Components.WebAssembly 3.0.0-preview.2 — the DataGrid, and rendering on the server first

The second preview of Cirreum.Components.WebAssembly 3.0.0. It finishes the work on `DataGrid` that preview.1 left for
later, and makes every component render on a server before WebAssembly takes over.

## What's in this preview

**`DataGrid` errors are yours to see.** Errors from `OnRowClicked`, `OnRowDoubleClicked`, `SelectedItemsChanged`,
`PageSizeChanged` and `IsRefreshingChanged` reach your `ErrorBoundary`, from the mouse and the keyboard. A row click
swallowed them, and an `async` handler's error was lost.

**`DataGrid` survives a lost connection.** When its script cannot be loaded, the grid logs the error and keeps showing and
sorting its rows, without the script's resizing and keyboard features. It threw.

**Columns can change after the first render.** Columns added, removed, shown or hidden later, for example with `@if` or
`Visible`, appear and go as they should. A removed column stayed, and still sorted and filtered the rows. A hidden column no
longer sorts the rows.

**Open rows stay open.** A row's details are kept open by its `ItemKey` when new data with the same rows arrives, and
through a sort, a search or a filter. They closed on every change of data. The grid no longer needs session storage, and the
package no longer brings `Cirreum.Storage.Browser`.

**`DataGrid` works under any culture.** Its columns threw under a culture that does not write the month first, such as en-GB
or de-DE. Cells with a `Format` use the culture, as the footer does, and number filters read and write the same way
everywhere.

**Every column type has a filter.** `Guid`, `char`, `DateOnly`, `TimeOnly` and `TimeSpan` columns get
`DataGridColumnFilterValue`, with the browser's date and time pickers. "Is null" works on nullable enums, and a blank filter
value removes the filter instead of filtering by 0.

**Footers and sorting fixed.** `Average` works for every numeric type, and `Sum` for `short`, `byte` and `ulong`. `Min`,
`Max` and sorting work on nested fields such as `Address.City`, also when an object above them is null. A default sort is
applied once, so a sort by another column sticks. Setting `Data` to null empties the grid and its pager.

**Rendering on the server first.** In a Blazor Web App that renders a page on the server and then hands it to WebAssembly,
every component renders without a browser:

- A `DataGrid` given its data from the start sends its rows, sorted. It sent "No records to display".
- `Tabs` sends its tabs, the active panel and its footer. It sent an empty tab strip.
- A test renders every public component this way, and fails for a new one without a case.

The README has a new section, "Rendering on the Server First", on what to expect and how `[PersistentState]` stops a page
from loading its data twice. Standalone WebAssembly remains the main target; Interactive Server and Auto are not supported.

**A dialog opened by the first page shows.** A dialog opened while the app's first page is drawn, for example in
`OnInitialized`, was lost because the layout's `DialogContainer` was not ready yet, and its `Result` never completed. This
was true in standalone applications too.

## Compatibility

Breaking since preview.1: the package no longer brings `Cirreum.Storage.Browser`; `DataGridColumn` loses
`MinDateTime`, `MaxDateTime`, `MinDateTimeOffset` and `MaxDateTimeOffset`; the methods of `DataGrid<TData>.KeyDownHandler`
return `Task`. Open rows are kept by `ItemKey`, so a grid whose rows are new objects on each load needs one. See
[MIGRATION-v3.md](MIGRATION-v3.md). This is a prerelease; the 3.0.0 surface may still change before GA.

## See also

- [MIGRATION-v3.md](MIGRATION-v3.md)
- [CHANGELOG.md](CHANGELOG.md) — `[Unreleased]` collects every 3.0.0 change across the previews.
- The samples' Blazor Web App (`samples/Cirreum.Components.Samples.WebApp`) runs the same pages as the standalone sample,
  rendered on the server first. Add `?static` to an address to see what the server sent.
