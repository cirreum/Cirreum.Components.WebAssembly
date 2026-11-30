# Cirreum.Components.WebAssembly 2.4.0 — controls that keep their own clicks and keys

## Why this release exists

Two components, `DataGrid` and the dropdown, each assumed that what they contained would stay
simple and stay still. A grid row assumed nothing inside it wanted the mouse or the keyboard.
A dropdown assumed its items and its selected value were fixed once it had rendered. Real
applications break both assumptions: they put a checkbox or a text field in a grid cell, they
build a menu from a list that changes, they change a selection from somewhere else on the page.

This release is what was found by testing those cases one at a time. One of them could stop an
application outright. The rest produced a control that did the wrong thing quietly.

## What's new

### A control inside a `DataGrid` row is left alone

A checkbox, an input, a select, a link, a button, or a label in a cell, or in a row's details,
now has its own mouse and keyboard.

- **Clicking one is not a click on the row.** It no longer raises `OnRowClicked`, changes the
  selection, or moves focus to the row. Before, the first click into a text field in another row
  did not land in the field, and a double-click on a checkbox opened the row's details.
- **Keys pressed in an editable one stay there.** Home, End, the arrow keys, Escape, and Ctrl+A
  act on the text. Before, the grid took them as navigation: Ctrl+A in a text field selected
  every row.
- **Shift or Ctrl with a click works inside a control.** A shift-click in a text field extends
  the text selection. Between rows it still extends the row selection without selecting the
  text in them.

The grid recognises the usual controls by itself. For anything else that takes its own clicks
and keys, mark it:

```razor
<DataGridColumn Header="Favourite">
    <span data-grid-interactive @onclick="() => ToggleFavourite(context)">★</span>
</DataGridColumn>
```

### A dropdown whose items change

- **The arrow keys can no longer stop the application.** An item that was removed stayed in the
  dropdown's list, and the arrow keys could try to focus it. That raised an unhandled error and
  the Blazor error bar. Any dropdown built from a list that can shrink was exposed, the `Tabs`
  overflow dropdown among them.
- **The active item stays on its value.** When a list shifts, the row for the selected value
  keeps the highlight and anything drawn from `IsActive`, where before it could move to a
  neighbour.
- **The arrow keys follow the order on screen**, however the items came to be there: a list
  rendered with `@key`, an item shown by a condition, or items from more than one loop.
- **An empty menu ignores the arrow keys** instead of raising an error.

### A dropdown whose selection changes from outside

With `IsDropMenu="false"`, the active item now follows `SelectedValue` when the parent supplies
a different one:

```razor
<DropdownButton TItemType="string"
                IsDropMenu="false"
                SelectedValue="@State.Priority"
                SelectedValueChanged="State.SetPriority">
    @foreach (var priority in Priorities) {
        <DropdownItemButton Value="@priority">@priority</DropdownItemButton>
    }
</DropdownButton>
```

Change `State.Priority` anywhere and the highlighted row, and a check mark drawn in an
`InteractiveTemplate`, move with it. A parent that supplies the same value on every render, a
constant used as the initial selection, is unaffected: a choice the user made is not reset.

The dropdown never chooses a value for the application. When the item for the selected value is
removed, no item is active and the value is unchanged. What happens next is the application's
decision.

## Compatibility

One behaviour changed on purpose, and it is why this is a minor release.

**A click on a control in a grid cell no longer runs the row's click.** Since 2.0.0 it did:
`OnRowClicked` was raised and the row was selected when a link or a button in a cell was
clicked. An application that relied on a button in a cell also selecting its row selects the row
in the button's own handler.

Everything else is a fix with no change for code that was working. No member was removed or
renamed.

The repository no longer holds the scripts and stylesheets compiled from each component's
`.ts` and `.scss`. They are built, as before, when the package is. Nothing in the package
changed because of it.

For anyone building this package themselves: build, then pack. `dotnet pack` on a fresh clone,
with no build before it, would have produced a package without its scripts. It now fails with
`CIRPACK001` and says so.

## See also

- `docs/CHANGELOG.md`, for each change in full
