# Cirreum.Components.WebAssembly 3.0.0-preview.1 — the component library on .NET 11

The first preview of Cirreum.Components.WebAssembly 3.0.0, the package's move to .NET 11.

## What's in this preview

**Targets `net11.0`.** `net10.0` applications stay on 2.x, which continues to be serviced.

**`DataGrid` filters include rows without a value.** "Not equal" and "does not contain" now show the rows that have no
value in the column. They left those rows out.

**Errors in your handlers are yours to see.** Several components swallowed an exception from the application's own handler, so
a click did nothing and nothing said why. They now reach your `ErrorBoundary`. `DataGrid` follows in a later preview.

**A broken dialog closes alone.** A dialog or toast that throws closes, and the rest of the page and the other dialogs stay.
The error is reported, and the caller finds it in `DialogResult.Error`.

**`TreeView` works from the keyboard.** The Tab key reaches the tree, and Home, End, Space and the first letters of a node do
what the W3C tree view pattern describes. Space and letters work in menus too.

**Menus and dropdowns leave the focus alone.** Click another field while one is open and you can type there at once.
A click on open space still gives the focus back to the button.

**Tooltip titles are text.** Markup in `Title` is shown, not rendered. Use `TitleTemplate` for markup.

**Components follow their parameters.** An inline `Dialog` shows and hides when `Visible` changes, an `AccordionItem`
opens and closes when `IsExpanded` changes, and a `Tab` removed with `@if` leaves. A `CollapseCard` keeps what the user
chose while the page redraws.

**A component survives a lost connection.** When a component's script cannot be loaded, the component keeps showing its
content and logs the error. `DataGrid` follows in a later preview.

**`Tabs` leaves its content alone.** Scrolling or resizing drew the panels again, which could close the open rows of a
`DataGrid` inside a tab. It now happens only when a tab is hidden or comes back.

**On the .NET 11 previews of `Cirreum.ExpressionBuilder`, `Cirreum.Storage.Browser` and `Cirreum.Startup`.**

## Compatibility

See [MIGRATION-v3.md](MIGRATION-v3.md). This is a prerelease; the 3.0.0 surface may still change before GA.

## See also

- [MIGRATION-v3.md](MIGRATION-v3.md)
- [CHANGELOG.md](CHANGELOG.md) — `[Unreleased]` collects every 3.0.0 change across the previews.
