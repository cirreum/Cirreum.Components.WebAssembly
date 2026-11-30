# Cirreum.Components.WebAssembly 2.5.0 — a navbar divider for every layout

## Why this release exists

`NavListItemDivider` had two forms: one that follows the navbar, a vertical rule that becomes a
horizontal line where the bar collapses, and one that is a vertical rule at every width. A
navbar that never expands, or a nav list laid out as a column, had no divider of its own. An
application that wanted one wrote the markup by hand.

This release adds the missing form and tightens the collapsed one. Together with the colour fix
in 2.4.1 it completes the divider.

## What's new

### A horizontal divider at every width

`NavListItemDivider` has a new `Orientation` parameter, used when `IsReactive` is `false`:

```razor
@* Follows the navbar: a vertical rule, a horizontal line where the bar collapses *@
<NavListItemDivider />

@* A vertical rule at every width *@
<NavListItemDivider IsReactive="false" />

@* A horizontal line at every width *@
<NavListItemDivider IsReactive="false" Orientation="Orientation.Horizontal" />
```

`Orientation` is a new enum with two values, `Vertical` and `Horizontal`. The default is
`Vertical`. The value is not used while `IsReactive` is `true`: a reactive divider chooses its
own direction from the width of the page.

### Less room taken in a collapsed navbar

The line a reactive divider becomes in a collapsed navbar had padding around it on top of its
own margin, 33 pixels in all for a one pixel line. It now takes 9. On a wide page nothing
changed.

### The divider takes the navbar's colour (2.4.1)

Released as a patch earlier the same day and repeated here because it belongs to the same work.
The divider was given a fixed white colour, so it could not be seen on a light navbar. It now
takes the colour of the text around it, and shows on a light or a dark navbar in either colour
mode.

A navbar gets its text colour from Bootstrap in the usual ways: a `text-bg-*` class, or
`data-bs-theme="dark"` on a bar with a dark background. A bar with a dark background and
neither of those has dark text, and so a dark divider.

## Compatibility

Nothing was removed or renamed, and existing markup renders as it did, with one visible
difference: a reactive divider in a collapsed navbar is shorter. An application that relied on
the old spacing adds its own with a class on the items around it.

`Orientation` is a new public type in the `Cirreum.Components` namespace. An application with
its own type of that name in scope qualifies one of them.

## See also

- `docs/CHANGELOG.md`, for each change in full
