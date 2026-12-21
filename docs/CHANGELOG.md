# Cirreum.Components.WebAssembly Changelog

All notable changes to **Cirreum.Components.WebAssembly** are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Breaking

- Targets `net11.0` only. `net10.0` applications stay on 2.x. See [MIGRATION-v3.md](MIGRATION-v3.md).
- Errors from your own handlers reach your `ErrorBoundary`. `ContextMenuButton`, `ContextMenuLink`, `TreeView` and
  `TextSearch` swallowed them, and `ToastContainer` only logged them. For `DataGrid`, see Changed.
- A dialog or toast that breaks closes by itself, and the others stay open. Its error is reported as Blazor's global error, or
  to an `ErrorBoundary` around the container.
- `DropdownBase.HandleSplitButtonClicked` returns a `Task`.
- The key handlers of `DropdownBase`, `ContextMenuBase` and `DataGrid<TData>.KeyDownHandler`, which the scripts call,
  return a `Task`.
- `Tooltip.Title` is shown as text. It was rendered as HTML, so a title made from user data could put markup in the page.
  `TitleTemplate` carries markup. The same goes for the `Tooltip` parameter of `DropdownButton` and the nav list components.
- `IToastService` has one method for each color instead of two. The calls stay the same.
- `ContextMenuBase.HandleEnterOrSpace` is gone. The browser turns these keys into a click.
- `ToastContainer` no longer takes a logger, and `ClickDetectorService` does.
- `FileSelector.OnSelected`, `OnCanceled` and `OnSelectionFailed` are `EventCallback`s, so the page redraws after them
  and their errors reach your `ErrorBoundary`. Markup that passes a method or a lambda is unchanged.
- The package no longer references `Cirreum.Storage.Browser`, and no component needs an `ISessionStorageService`. The
  `DataGrid` kept its open rows there. An application that uses the storage itself references it directly.
- `DataGridColumn` no longer has `MinDateTime`, `MaxDateTime`, `MinDateTimeOffset` and `MaxDateTimeOffset`. Nothing read
  them. A date filter starts at the earliest and latest dates in the column.

### Added

- `DialogResult.Failed` and `DialogResult.Error`, for a dialog that an exception closed. Such a dialog also counts as
  `Cancelled`.
- `TreeView.AriaLabel`, the name that a screen reader gives the tree. The default is "treeview", as before.
- `FileSelector.DropTargetId`, another element that takes dropped files for the selector, such as a message box. Only
  drags that carry files are taken, and the element has a `drop-files` attribute while files are over it.
- `FileSelector.PasteTargetId`, an element that takes pasted files for the selector, such as a screenshot pasted into a
  message box. A paste that carries text is left to the element.
- `DataGridColumnFilterValue`, the filter for `Guid`, `char`, `DateOnly`, `TimeOnly` and `TimeSpan` columns, beside the
  other column filters.
- `DialogBody`, `DialogButtons` and `DialogFooter`, for the parts of a dialog. They render the `dialog-body`,
  `dialog-buttons` and `dialog-footer` sections, and keep a `class` you add.

### Changed

- The `DataGrid` filters "not equal" and "does not contain" include the rows that have no value in the column.
- Applying a `DataGrid` filter with a blank value removes the column's filter. A blank number filtered by 0.
- Errors from a `DataGrid`'s `OnRowClicked`, `OnRowDoubleClicked`, `SelectedItemsChanged`, `PageSizeChanged` and
  `IsRefreshingChanged` reach the application's error boundary, including from the keyboard. A row click swallowed
  them; a double-click and the keyboard sent them past the boundary; an `async` handler's error was lost.
- The `DataGrid` loads its script like the other components: a failed load is tried again, then logged, and the grid
  works without the script's resizing and keyboard features. It threw.
- A hidden `DataGrid` column no longer sorts the rows, as its filter already did not filter them. Its sort comes back
  when it is shown again.
- References `Cirreum.ExpressionBuilder` and `Cirreum.Startup` 2.0.0-preview.1.
- `FileSelector` calls `OnSelectionFailed` with the names of the files it leaves out: over `MaximumFileSize`, or of a
  type that `Accept` does not allow. Browsers apply `Accept` only to the file dialog, so dropped files were not checked.
  When no file is left it no longer calls `OnSelected` with an empty list, and it clears the input.
- A `FileSelector` without `Multiple` refuses several files through `OnSelectionFailed`. Several dropped files were
  accepted.
- `RedirectToUnauthorized` takes `UnauthorizedPage` from the application's base address, also with a leading slash, so an
  application under a sub-path stays in it. A full address is used as it is.
- A scrollable dialog leaves `0.5rem` at the bottom on screens narrower than 576px, and keeps `4rem` at the top, clear of
  the app's header. A centred one now starts at the top margin when the margins differ. Its height is the part of the
  window the user sees (`100dvh`), so on a phone the browser's toolbar no longer hides its bottom.
- A `DataGrid` keeps a row's details open by its `ItemKey`. New data with the same rows, a sort, a search or a filter
  leaves them open while the row stays on the page. They closed on every change of data, and an open row moved to another
  item when the rows were sorted. Changing page still closes them.
- An inline `Dialog` shows and hides when `Visible` changes, and follows a change to `Title`, `TitleIcon`, `Width` and
  `Size`. Changes to `Visible` were ignored. The same value again, as when the page redraws, leaves the dialog as the user
  left it.

### Fixed

- `Tabs` no longer draws the content of its panels again on every scroll and resize, only when a tab is hidden or comes back.
  A `DataGrid` in a tab closed its open rows each time when the page built its list while rendering.
- Errors from `DropdownButton`'s `OnSplitButtonClicked`, `Tooltip`'s `IsOpenChanged` and `TreeView`'s `OnNodeExpanded` and
  `OnNodeCollapsed` reach the `ErrorBoundary`. Those from an `async` handler were lost.
- `TreeView` can be used with the keyboard alone, as the W3C tree view pattern describes. The Tab key enters at the selected
  node, or at the first one, and leaves with one press. It skipped the tree. Home, End, Space and jumping to a node by its
  first letters work. The tree no longer blocks keys that it does not use, such as F5.
- The accessible name of `TreeView` is on the element with the `tree` role. It was on an element around it.
- Space, and jumping to an item by its first letter, work in a menu.
- `TreeView`'s `OnNodeCollapsed` is raised for every node that the user collapses. It was raised only while another node was
  selected. The arrow keys raise `OnNodeExpanded` and `OnNodeCollapsed` too.
- Clicking another field while a dropdown or menu is open leaves the focus in that field, and Tab goes on to the next control.
  The focus went back to the button. It still does after a click on open space.
- Opening a context menu while another is open no longer mixes the two. An item kept the `OnClick` and `Value` of the first
  menu's item where its own were not set.
- A second click while an asynchronous `OnDropdownShow` is running no longer throws.
- A `Dropdown` or `Popover` that is removed while open stops listening for clicks.
- Errors from an `async` `Popover.OnOpenChanged` reach the `ErrorBoundary`. They were lost.
- `ContextMenuLink` can be followed with the keyboard, and `IsDisabled` disables it and shows it as disabled.
- A right-click elsewhere closes an open dropdown, menu or popover, as a left click does.
- A `Tooltip` with a `Delay` below 100 shows at once, as documented. It never showed.
- Hovering a `Tooltip` without a `TooltipContainer` in the layout logs a warning. It threw.
- A toast with a `Timeout` of zero stays until the user closes it, as documented. It closed after the default time.
- `IToastService.ShowSuccess("message", "title")` compiles, and so do the other colors. Two overloads matched equally.
- `ToggleElementClass` without `force` adds the class when it is missing. It only ever removed it.
- A mouse button listener no longer blocks the id of an element that has gone away.
- A dialog that is closed again while it fades out no longer counts as two closed dialogs.
- Errors from a menu's handlers, such as `OnItemSelected` and a `MenuItem`'s `OnClick`, reach the `ErrorBoundary` around the
  menu. The items are drawn by the `MenuContainer` in the layout, so the errors missed it.
- A menu that is open when its page goes away closes. It stayed on the screen.
- A dialog that cannot be made draggable writes to the browser console. It showed the user a browser alert.
- A component whose script cannot be loaded keeps showing its content. The script is requested a second time, and the error
  is logged. The failure went to the `ErrorBoundary`.
- An error in a handler wrapped with `EventUtil.AsNonRenderingEventHandler` reaches the `ErrorBoundary` around the
  component. It went to the application's global error handler.
- `DropdownButton`, `NavListDropdownButton`, `ContextMenuButton`, `ContextMenuLink` and `Tabs` can render on a server. They
  loaded a script before there was a browser.
- `Tabs` draws its tabs, the active panel and its footer in its first render, so a server render sends them. It sent an
  empty tab strip until the browser took over.
- A dialog that the first page opens while it is drawn, for example in `OnInitialized`, shows. It was lost because the
  layout's `DialogContainer` was not ready yet, and its `Result` never completed.
- A `Tab` that the page removes, for example with `@if`, leaves with its panel. It stayed. When it was the selected tab,
  the tab that takes its place is selected, and `OnTabChanged` is raised.
- A tab that is not selected has `aria-selected="false"`, so a screen reader can tell. The attribute was missing.
- An `AccordionItem` opens and closes when `IsExpanded` changes, and closes the others when only one may be open. Changes
  were ignored. An item that is removed no longer takes part when the others open and close.
- A `CollapseCard` without `@bind-IsCollapsed` keeps what the user chose when the page redraws. It went back to its
  parameter.
- Closing a dialog no longer builds the dialogs above it again, which lost what had been typed in them.
- Escape closes a window dialog after it has been dragged by its title. Dragging took the focus away from the dialog.
- A `TreeView` node that arrives selected is selected and shown when the data comes after the tree first rendered. The
  selection was lost.
- `AutoExpandAll` opens data that arrives after the tree first rendered, and opens the branches before they are drawn. A
  branch the user closed stays closed when the page redraws.
- `TreeView.RemoveNode` clears the selection when it removes the selected node or a branch that holds it, and takes the
  selection's mark off the parents. A removed top-level node leaves the tree. It stayed on the screen.
- The README shows the real namespaces and stylesheet paths, the containers every layout needs, and what a host without
  `Cirreum.Runtime.Wasm` has to supply. Its dialog margin example works: `Dialog` takes no class, and the selector has to
  beat the dialog's scoped style. It explains the dialog sections (`dialog-body`, `dialog-buttons`, `dialog-footer`)
  and lists the components by their names, with the services apart.
- A static `Dialog` leaves the `DialogOptions` it is given as they were. It set their `Visible`, so a dialog that used the
  same options afterwards opened at once.
- The README's first dialog example opens and closes. Without `Options` it was drawn in the page and always showing.
- A `DataGrid` renders under any culture. Its columns threw under a culture that does not write the month first, such as
  en-GB, de-DE, fr-FR or es-MX.
- A `DataGridColumn` with a `Format` formats its cells with the culture, as its footer does. It used the UI culture.
- `Guid`, `char`, `DateOnly`, `TimeOnly` and `TimeSpan` columns have a filter. It opened empty. Dates and times use the
  browser's pickers and start at the column's first and last values.
- "Is null" and "Is not null" work on a nullable enum column. They threw.
- A `DataGrid` given its data from the start shows its rows in its first render, so a server render sends them. It sent
  "No records to display", and a WebAssembly app showed that briefly before the rows. `IsLoading`, the refresh button
  and `RefreshAsync` work as before.
- Sorting a `DataGrid` by a nested field, such as `Address.City`, works when an object above it is null; those rows
  sort with the empty values. It threw.
- The `DataGrid` pager centers its items when they wrap onto more than one line, as intended. Its script was given the
  pager instead of the table and never ran.
- `DataGrid` columns can be added, removed, shown and hidden after the first render. A column added later did not
  appear; a removed column stayed, and still sorted and filtered the rows; later changes to `Visible` were ignored. A
  column added later goes after the others. A change to `Visible` shows or hides the column even when the user chose
  otherwise in the column chooser.
- A number filter starts with values its input can show under any culture. Under a culture with a decimal comma, such as
  de-DE, a fractional value was written with a comma and the input showed nothing.
- Setting a `DataGrid`'s `Data` to null empties it: no rows, no pager, and nothing to page through. The old rows could
  still be reached by paging. Data that comes afterwards starts at the first page.
- `Average` in a `DataGrid` footer works for every numeric type, and `Sum` for `short`, `byte` and `ulong`. It threw for
  `int`, `long`, `int?` and `double`. Whole numbers add up as `long` and average as `double`; `ulong` and `decimal` as
  `decimal`. Empty values are left out.
- The footer's `Min` and `Max`, and the values a number or date filter starts with, work for a nested field such as
  `Place.Floor`. They were empty.
- `DefaultSortColumn` and `DefaultSortDescending` set the first sort only. A column with a template applied them again
  each time the page redrew, so a sort by another column did not stick, and the default column could not go back to
  ascending.
- A `DataGrid` whose columns are all hidden says "No columns to display...". It showed empty rows.
- Enter in `TextSearch` searches once. The search that typing had scheduled ran again afterwards.
- `FileSelector.Reset` clears the input without an `AnchorId`. It did nothing.
- A file dropped on a `FileSelector` is taken wherever it lands on the panel. While dragging, the highlight went off and on
  as the pointer moved over the content, and a drop at such a moment was lost or opened the file in the browser. The
  highlight also stayed on after a drop that selected nothing.
- `LoginHint` and `DomainHint` on `LoginButton` and `RedirectToLogin` reach the identity provider with OIDC too. They were
  sent under MSAL's names only, which the OIDC client ignores. Both names are sent now.
- `ClientAuthenticationView` runs the application's `OnLogInSucceeded` and `OnLogOutSucceeded`, after its telemetry. It
  replaced them.
- An open `TreeView` branch shows all its nodes. A branch taller than 1000px was cut off, and the nodes past that point
  could not be reached by scrolling. Browsers that can animate to `auto` still slide a branch open; the others open it at
  once. With reduced motion there is no animation.

## [2.5.2] - 2026-12-14

### Updated

- Updated NuGet packages (.NET 10.0.16 security servicing wave).

## [2.5.1] - 2026-11-30

### Fixed

- **`NavListItemDivider`'s vertical rule was taller where it follows the navbar than where it
  does not.** On a wide page the reactive divider had half the padding above and below that a
  divider with `IsReactive="false"` has, so the two did not match side by side. Both now have
  the same padding.

## [2.5.0] - 2026-11-30

### Added

- **`NavListItemDivider.Orientation`**, with the new `Orientation` enum (`Vertical`,
  `Horizontal`). A divider with `IsReactive="false"` is drawn as a vertical rule, as before, or
  with `Orientation="Orientation.Horizontal"` as a horizontal line at every width: the divider
  for a navbar that never expands, or for a nav list laid out as a column. The default is
  `Vertical`. The value is not used while `IsReactive` is `true`.

### Changed

- **`NavListItemDivider` takes less room in a collapsed navbar.** The line it becomes there had
  padding around it on top of its own margin. The padding is gone and the margin is smaller, so
  the divider takes about a quarter of the height it did in the collapsed menu. On a wide page
  nothing changed.

## [2.4.1] - 2026-11-30

### Fixed

- **`NavListItemDivider` was white whatever the navbar.** Its rule, and the line it becomes
  where the navbar collapses, were given a fixed white colour, so on a light navbar the divider
  could not be seen. It now takes the colour of the text around it, as a `vr` and an `hr` do
  by themselves, and shows on a light or a dark navbar in either colour mode.

## [2.4.0] - 2026-11-30

### Added

- **`data-grid-interactive`.** An attribute for an element inside a `DataGrid` cell or row
  details that takes its own clicks and keys but is not one of the controls the grid recognises
  by itself: a link, a button, an input, a select, a text area, a label, or an element with one
  of the common control roles.

### Changed

- **A click on a control inside a `DataGrid` row is no longer a click on the row.** Clicking a
  checkbox, an input, a select, a link, a button, or a label in a cell also ran the row's own
  click: it raised `OnRowClicked`, changed the row selection, and, when it was a different row
  from the current one, moved focus to the row. So the first click into a text field in
  another row did not land in the field, and a double-click on a checkbox opened the row's
  details. The click now belongs to the control alone. Since 2.0.0 the row click ran for these
  deliberately; a consumer who relied on a button or link in a cell also selecting its row
  selects the row in that control's own handler.

### Fixed

- **The `DataGrid` took keys away from controls inside it.** Its keyboard handling covers the
  whole table body, the row details included, and acted on every key it knows wherever the key
  was pressed. In a text field, a text area, or a select inside a cell or a row's details, Home
  and End did not move the caret, the arrow keys moved through the rows, Escape cleared the
  row selection, and Ctrl+A selected every row instead of the text. Keys pressed in an editable
  control are now left to it.
- **Shift or Ctrl with a click did nothing inside a control in a `DataGrid`** that allows row
  selection. The grid cancels that mouse press so that extending the row selection does not
  also select the text between the rows, and it cancelled it everywhere in the table. A
  shift-click in a text field now extends the text selection.
- **Arrow keys in a dropdown could stop the application after its items changed.** An item
  added itself to its dropdown's list when it was created and was never removed from it. Once
  an item was no longer rendered, the arrow keys could reach it and try to focus an element
  that was gone, which raised an unhandled `JSException` ("Unable to focus an invalid
  element") and showed the Blazor error bar. An item now leaves the list when it is removed.
  Any dropdown whose items come from a list that can shrink was exposed, the `Tabs` overflow
  dropdown among them.
- **The active item could move to the wrong row when a dropdown's items changed.** A list
  rendered without `@key` reuses its item components by position, so removing or inserting an
  item gives the remaining components new values. The dropdown tracked the active item by
  component, so with `IsDropMenu="false"` the active state stayed on a row that now showed a
  different value. The active item is found again by value whenever an item's value changes.
- **The arrow keys could visit a dropdown's items out of order.** The keyboard moved through the
  items in the order they were created. That matches the order on screen until an item is
  created between others — a list rendered with `@key`, an item shown by a condition, or
  items from more than one loop — after which the new item was reached last. The order is now
  read from the menu itself, so focus moves through the items as they appear.
- **An arrow key on a dropdown with no items** could raise an unhandled exception; it now does
  nothing.
- **A pack with no build before it could produce a package without its scripts.** The scripts
  compiled from TypeScript are not in the repository, and which files a package holds is settled
  before they are compiled. `dotnet pack` on a fresh clone gave a package with none of the
  twelve, and no warning. The published packages were never affected: the publish workflow
  builds and then packs. Such a pack now fails with `CIRPACK001`, naming the scripts and saying
  to build first.
- **A dropdown item used outside a dropdown** now says so: it threw an `Exception` whose message
  blamed a mismatched `TItemType`. It throws an `InvalidOperationException` naming both causes.
- **A selection dropdown did not follow its `SelectedValue` when the parent changed it.** With
  `IsDropMenu="false"`, the active item was set when the items were first rendered and on a
  click, and never again: a parent that later supplied a different `SelectedValue` left the
  active item, and anything drawn from `IsActive`, on the old one. The active item now follows
  the parameter when the parent supplies a different value. A parent that supplies the same
  value on every render — a constant used as the initial selection — is unaffected, so a
  selection the user made is not reset.

## [2.3.0] - 2026-11-29

### Added

- **`$btn-primary-hover-bg-dark` and `$btn-primary-active-bg-dark`** — optional theme variables
  for the dark-mode primary button's hover and pressed fills. Both are `null` by default, which
  leaves them to Bootstrap: a fill carrying light text darkens, one carrying dark text lightens.
  For a theme whose dark-mode primary is pale, with dark text on it, that second case is close
  to no change, and the theme names the two fills itself. Both must be set for either to apply.
- **`$table-primary-color` and `$table-primary-color-dark`** — optional theme variables for the
  text colour of the primary table in light and dark mode. Both are `null` by default, which
  keeps black or white, whichever contrasts. The table's stripes, hover and active rows, and
  borders are derived from the text colour.

- **A navbar on a theme colour: `.navbar.text-bg-{color}`.** A navbar given a `text-bg-*` class
  takes that colour as its background and draws its brand, links, and toggler in the text colour
  that belongs on it, in either colour mode. Bootstrap's way to a coloured navbar —
  `bg-primary` with `data-bs-theme="dark"` — assumes a theme colour is the same in both modes:
  inside that dark scope `bg-primary` is the dark-mode primary, which in a theme like Aspire is
  a pale fill under white navbar text. A text input or select inside such a navbar has a
  stronger border, keeps it on focus, and draws the focus underline in its own emphasis colour;
  the usual underline is the primary colour, which on a primary bar is the bar itself.

### Fixed

- **A blockquote's attribution line was close to invisible in dark mode.** `.blockquote-footer`
  was a fixed dark grey (`#494c51`) in every theme and both colour modes, which reads on a light
  background and has a contrast of about 1.9:1 on a dark one. It now uses the theme's secondary
  emphasis colour (`--bs-secondary-text-emphasis`), which follows the colour mode: a darker shade
  of the theme's secondary colour in light mode, a lighter tint of it in dark.
- **Active pills and dropdown items ignored a theme's dark-mode colours.** The dark-mode
  variables for them (`$nav-pills-link-active-*-dark`, `$dropdown-link-active-*-dark`) were
  defined and never applied, so both kept the light-mode primary in dark mode while buttons,
  links, and list groups moved to the dark-mode one. They are applied now. It shows in the themes
  whose dark-mode primary differs from the light one: Aspire and Aqua.
- **Text on Aspire's dark-mode primary was white on light purple.** Aspire's dark-mode primary
  is a light purple, and the text placed on it by active list items — and now by active pills and
  dropdown items — was white, a contrast of 1.8:1. That text, and the primary button's, is now
  a deep shade of the theme's accent (`#1c1333`), about 9.6:1. The button's text was the page's
  near-black (`#1f1f1f`), which read as the page showing through the fill.
- **The Aspire theme's dark-mode primary button barely changed on hover.** Its fill is a pale
  purple carrying dark text, and the default hover for such a button is the same fill made a
  little paler. Hover and pressed now move towards the theme's saturated accent, a step as
  visible as the other themes' hover.
- **A coloured table's text changed colour from row to row.** The text of striped, hover, and
  active rows was chosen separately from the table's, by contrast against each row's background.
  The table fills are the theme colours at full strength, close enough to the contrast threshold
  that a stripe's small shift tipped the choice: white text on the table, black on its striped
  rows, white again on hover. Every row state now uses the table's text colour, in every theme
  and both colour modes; the row backgrounds are unchanged. On some mid-tone fills a striped or
  hover row's contrast is now a little under the plain row's (4.7:1 to 4.0:1 at the largest).
- **The Aspire theme's dark-mode primary table used black on pale purple.** Its text is now the
  same deep shade of the accent as the theme's button and active-item text, and because a
  table's stripes, hover row, and borders are its fill with some of the text colour mixed in,
  they stay purple where they were drifting towards grey.
- **The Aspire theme's light-mode primary table had black text where its primary button has
  white.** On Aspire's purple, black measures a higher contrast than white (5.1:1 against 4.1:1),
  so the table got black while the button, on the same fill, is set to white. The table now
  matches the button.
- **Secondary emphasis text was dim in the Aspire theme's dark mode.** Aspire's secondary colour
  is a dark grey, so the tint every theme uses for dark-mode emphasis text left Aspire's at a
  contrast of about 4.6:1 on the page background, against 6.2:1 or more elsewhere. Aspire now
  tints it further, to about 6.7:1. This lightens `.text-secondary-emphasis` and the text of
  secondary alerts and list items in Aspire's dark mode, as well as the blockquote attribution.

## [2.2.0] - 2026-11-29

### Added

- **`CollapseCard.CollapseButtonPlacement`** — places the collapse toggle button at the `Start` of
  the header, before the title, or at the `End`, after the title and the copy button. The default
  is `End`, which is the existing layout. At the start the chevron points right when collapsed and
  down when expanded; at the end it keeps pointing down and up.

## [2.1.0] - 2026-11-29

### Added

- **`$primary-text-dark` and `$success-text-dark`** — optional theme variables for the dark-mode
  colour of a theme colour where it is used as text rather than as a fill: `btn-outline-{color}`
  (text and border at rest; hover and active still fill with the theme colour), `.text-{color}`,
  and `.link-{color}`. Unset by default, in which case those keep using the colour's `-dark` value
  as before. Both feed the `$theme-text-colors-dark` map.

### Changed

- **Excel theme: Success is emerald (`#00856a`)**, replacing `#0e700e`. The old value was a dark
  green close to the Excel Green primary (`#217346`), so the two were hard to tell apart. White text
  on the new fill measures 4.6:1, as does the colour as text on white.

### Fixed

- **Primary used as text was unreadable in dark mode in the Default and Excel themes.** Their
  primaries (`#375a7f`, `#217346`) are fill colours; as outline-button, `.text-primary`, or
  `.link-primary` text they measured about 1.8:1 and 2.3:1 against a dark card. Both themes now set
  `$primary-text-dark` to a lighter tint of the same colour (`#879cb2`, `#7aab90`), which measures
  4.67:1 and 5.06:1 on a dark card and 5.83:1 and 6.32:1 on the page background. Fills —
  `btn-primary`, `text-bg-primary`, active items, checked switches — are unchanged, as is light mode.
- **Success used as text was unreadable in dark mode in the Excel theme** (about 2.6:1 on the page
  background). The theme now sets `$success-text-dark` to `#3cc9a7`, which measures 7.93:1 there.
- **`STYLES.md`** listed the Default theme's primary and secondary as `#2c3e50` / `#95a5a6`; they
  are `#375a7f` / `#6c757d`.

### Updated

- Updated NuGet packages (.NET 10.0.15 servicing wave).

## [2.0.0] - 2026-10-27

### Breaking

- **`IThemeModeChangedRef.ModeChanged` takes only `isDarkMode`.** The JavaScript monitor no
  longer reads the stored mode preference and passes it along; it reports the system change
  and the .NET side, which already holds the user's preference, decides whether to follow it.
  On a fresh browser nothing is stored, so the old callback compared `null` to `"auto"` and
  ignored every system change until the user picked a mode explicitly. Implementations drop the
  second parameter. See `docs/MIGRATION-v2.md`.
- **`IJSAppModule.ForceUpdatePopperJS` is removed**, with the module's `updatePopper` export.
  `ShowPopperJS` returns a string id and `ClosePopperJS` takes one; the force-update member took
  an `int`, so the JavaScript map lookup could never match and the call was a silent no-op.
  Nothing in the framework or its consumers called it. A member nothing exercises is removed
  rather than corrected; a popover that needs a forced reposition brings it back with its
  consumer.
- **The four bounding-rect accessors return `DomRect?`.** The JavaScript returned `null` for a
  missing element throughout; the C# signatures said otherwise. `Menu` already null-checked.
- **Module-level JavaScript signatures.** For anyone importing `cirreum-interop.js` directly:
  `addElementClassIfScrollbar` and `removeElementClasses` take a `string[]` instead of a rest
  parameter (the .NET side passes an array as one argument, so a rest parameter received the
  array as a single token and two classes became `a,b`); `monitorSystemThemeMode` invokes
  `OnModeChanged(isDark)` with one argument; `getFormattedSamples` is removed, since it was
  reachable only by importing the module (the demo defines its own global of that name).

### Fixed

- **A link inside a DataGrid cell navigates** ([#3](https://github.com/cirreum/Cirreum.Components.WebAssembly/issues/3)).
  Every data row carried `@onclick:preventDefault`, so a click on an `<a>` in a cell bubbled to
  the row, had its default action cancelled, and Blazor's link interception never ran; the same
  applied to a checkbox or label a consumer placed in a cell. A `<tr>` has no default action of
  its own, and nothing the grid renders inside a row depends on the cancellation, so it is
  removed. The row still stops propagation and still handles the click, so `OnRowClicked` and
  row selection fire for a link click as for any other; the row cannot see the click's target
  from C#, and stopping propagation in JavaScript for anchors would also stop the click
  reaching Blazor's own navigation listener. Consumers who added `@onclick:stopPropagation` to
  their anchors as a workaround can remove it.
- **A keyboard-activated `Menu` opens at its trigger.** Enter or Space on the trigger raises a
  click with zero coordinates. `ShowAsync` already fetched the trigger's rect for that case but
  only used it when `Anchored` was set, so an unanchored menu opened at the page origin. It now
  opens below the trigger, left-aligned, whenever the pointer position is unusable.
- **The DataGrid column-chooser button toggles again.** A 2025-11-23 clean-up removed the
  popover `OnOpenChanged` handler that set `IsPopoverOpen`, so the flag was never true: a second
  click reopened instead of closing and the button never showed as active. The chooser now
  tracks the state itself in `ShowChooser`/`HideChooser`, without subscribing to the popover:
  the old callback fired from the popover's after-render, re-rendered the chooser, whose
  after-render re-rendered the popover while Popper was still applying its initial position.
  That after-render update of the popover is removed with it. The same clean-up had dropped
  the re-render from `Popover.Close()`, so a popover closed by a caller outside its render tree
  (the chooser renders its popover inside the grid) kept its un-positioned markup until
  something else re-rendered; `Close()` re-renders the popover again.
- **Mouse button listener no longer consumes clicks it is not for.** `handleClick` called
  `preventDefault` before checking the button, so a right-button listener on a container
  suppressed the default action of every left click inside it (links, checkboxes, labels).
  Only the trigger button's events are prevented and stopped now. On touch, a left-button
  trigger raised the callback on `touchstart` and again on the browser's synthesized `click`;
  it now relies on the click alone. A right-button long press suppresses the native
  `contextmenu`/`click` the same touch produces, so it raises once, and `touchmove` cancels it.
- **`getScrollPosition` returns the document scroll only.** It added the scroll offsets of
  every scrollable ancestor of the focused element, which `Menu` then added to a
  viewport-relative rect that already reflects inner scrolling. A trigger inside a scrolled,
  focused container positioned its menu off by that container's scroll.
- **`getAccurateBoundingClientRect` no longer double-counts transforms.** It added the CSS
  transform's translation to a rect that already included it, and shifted `Left`/`Top` while
  leaving `X`/`Y` raw. Position now comes from the rendered rect as is; size from the layout
  box, which is the distinction the function exists for.
- **`monitorBreakpointChanges` replaces an existing listener for the same breakpoint** instead
  of stacking a second one and dropping the first's abort controller.
- **Stylesheet lookups escape the href** (`CSS.escape`) before building an attribute selector.
- **.NET callback failures are reported to the console** rather than surfacing as unhandled
  promise rejections attributed to no caller.
- `MouseButton` and `MouseButtonEventType` use `JsonStringEnumMemberName`; the
  `JsonPropertyName` attributes they carried are not honoured on enum members and the names
  were matching by case-insensitive fallback.

### Changed

- **Scrollbar detection no longer injects a `<style>` element.** The probe changed nothing the
  subsequent read depended on, and an injected style element is blocked under a policy that
  separates `style-src-elem` from `style-src-attr`. This removes the framework's only
  obstacle to that hardening.

## [1.0.51] - 2026-10-25

### Updated

- Updated NuGet packages.

## [1.0.50] - 2026-08-23

### Updated

- Updated NuGet packages.

## [1.0.49] - 2026-08-20

### Updated

- Updated NuGet packages.

## [1.0.48] - 2026-08-18

### Updated

- Updated NuGet packages.

## [1.0.47] - 2026-08-16

### Updated

- Updated NuGet packages.

## [1.0.46] - 2026-08-03

### Updated

- Updated NuGet packages.

## [1.0.45] - 2026-07-29

### Updated

- Updated NuGet packages.

## [1.0.44] - 2026-07-20

### Updated

- Updated NuGet packages.
- Updated TypeScript to use latest version `7.0.0` and ES2025

## [1.0.43] - 2026-07-18

### Updated

- Updated NuGet packages.

## [1.0.40] - 2026-07-04

### Updated

- Updated NuGet packages.

## [1.0.39] - 2026-07-04

### Updated

- Updated NuGet packages.

## [1.0.38] - 2026-06-05

### Fixed

- Updated dependencies to their latest versions to pick up upstream fixes:
  - `Cirreum.Startup` `1.0.116` → `1.0.117`
  - `AspNetCore.SassCompiler` `1.99.0` → `1.100.0`
  - `Microsoft.AspNetCore.Components.WebAssembly.Authentication` `10.0.7` → `10.0.8`

## [1.0.37]

Baseline entry. Prior history predates this changelog.
