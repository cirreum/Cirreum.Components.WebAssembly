# Cirreum.Components.WebAssembly

[![NuGet Version](https://img.shields.io/nuget/v/Cirreum.Components.WebAssembly.svg?style=flat-square&labelColor=1F1F1F&color=003D8F)](https://www.nuget.org/packages/Cirreum.Components.WebAssembly/)
[![NuGet Downloads](https://img.shields.io/nuget/dt/Cirreum.Components.WebAssembly.svg?style=flat-square&labelColor=1F1F1F&color=003D8F)](https://www.nuget.org/packages/Cirreum.Components.WebAssembly/)
[![GitHub Release](https://img.shields.io/github/v/release/cirreum/Cirreum.Components.WebAssembly?style=flat-square&labelColor=1F1F1F&color=FF3B2E)](https://github.com/cirreum/Cirreum.Components.WebAssembly/releases)
[![License](https://img.shields.io/badge/license-MIT-F2F2F2?style=flat-square&labelColor=1F1F1F)](https://github.com/cirreum/Cirreum.Components.WebAssembly/blob/main/LICENSE)
[![.NET](https://img.shields.io/badge/.NET-11.0-003D8F?style=flat-square&labelColor=1F1F1F)](https://dotnet.microsoft.com/)

A complete, production-ready UI component library for **Blazor WebAssembly**, built as part of the Cirreum application framework.

## Overview

**Cirreum.Components.WebAssembly** provides a comprehensive suite of reusable, theme-aware UI components used across real-world enterprise applications.  
It includes layout primitives, dialogs, selectors, behaviors, authentication helpers, utilities, and a full Bootstrap-based theming system featuring **light/dark mode** and **color schemes**.

---

## Features

### Complete Component Suite

Layout and navigation, inputs, overlays, data display, spinners and authentication helpers, plus the services that open
dialogs, toasts and menus from code. See [Components](#components) for the full list.

### Authentication & Utility Components

> **Note:** Authentication components are designed specifically for Blazor WebAssembly authentication flows.

These are in the `Cirreum.Components.Authentication` namespace.

- **LoginButton** - Quick authentication trigger  
- **RedirectToLogin** / **RedirectToUnauthorized** - Navigation helpers  
- **ClientAuthenticationView** - Remote authentication component that automatically captures user identity and tenant information on login/logout
- **ITelemetryUserContext** - Abstraction for propagating authenticated user context to any telemetry provider (Application Insights, OpenTelemetry, etc.)
- Auth utility helpers  

### Bootstrap-Based Theme System

Cirreum includes a **production-grade SCSS theming pipeline** with multiple pre-compiled color schemes:

- `cirreum-bootstrap-default.scss`  
- `cirreum-bootstrap-aqua.scss`  
- `cirreum-bootstrap-aspire.scss`  
- `cirreum-bootstrap-excel.scss`  
- `cirreum-bootstrap-office.scss`  
- `cirreum-bootstrap-outlook.scss`  
- `cirreum-bootstrap-windows.scss`  
- `cirreum-spinners.scss`

All themes support:

- Light mode  
- Dark mode  
- Auto (system theme)  
- CSS variable overrides  
- Extensible SCSS customization  

### Modern UX Behaviors

- Click-outside detection  
- Focus trapping  
- Responsive breakpoint monitoring  
- Scroll position & visibility behaviors  
- Smooth navigation utilities  
- Element metrics and interop helpers  

---

## Installation

```bash
dotnet add package Cirreum.Components.WebAssembly
```

The package targets `net11.0`. It is built for Blazor WebAssembly: a standalone app, or a Blazor Web App whose pages
render on the server and then run in WebAssembly.

---

## Getting Started

### 1. The host

**With `Cirreum.Runtime.Wasm`** (`DomainApplication.CreateBuilder(args)`), the host already registers the services and
loads the scripts the components need. Go on to step 2.

**Without it**, the host has to supply what the runtime would:

- The component services: `builder.Services.AddCoreComponents()`.
- An `IJSAppModule` (in `Cirreum.Components.Interop`). Call `IJSAppModule.InitializeAsync()` before the first component
  renders.
- The click detector: register `ClickDetectorService` as `IClickDetectorService`, and call its `InitializeAsync()` at
  startup, as for the module.
- `IBreakpointMonitor`, if you use it: register `DefaultBreakpointMonitor` and start it the same way.
- An `ITelemetryUserContext`, if you use `ClientAuthenticationView`. `NullTelemetryUserContext` records nothing.
- The scripts that popovers, tooltips, dropdowns and draggable dialogs use, before the Blazor script:

```html
<script src="_content/Cirreum.Components.WebAssembly/js/popper.min.js"></script>
<script src="_content/Cirreum.Components.WebAssembly/js/draggabilly.pkgd.min.js"></script>
```

### 2. The stylesheets

Reference one color theme, and the icons and spinners if you use them:

```html
<link rel="stylesheet" href="_content/Cirreum.Components.WebAssembly/css/cirreum-bootstrap-default.css" />
<link rel="stylesheet" href="_content/Cirreum.Components.WebAssembly/css/bootstrap-icons.min.css" />
<link rel="stylesheet" href="_content/Cirreum.Components.WebAssembly/css/cirreum-spinners.css" />
```

### 3. The namespaces

```razor
@using Cirreum.Components
@using Cirreum.Components.Authentication
```

### 4. The containers

Dialogs, menus, toasts and tooltips are drawn by containers. Put each one in your layout once, outside the
`ErrorBoundary` around the body:

```razor
<ErrorBoundary>
    @Body
</ErrorBoundary>

<DialogContainer />
<MenuContainer />
<ToastContainer />
<TooltipContainer />
```

Without a `TooltipContainer`, tooltips do not show, and a warning is logged.

### 5. Use a component

```razor
<button class="btn btn-primary" @onclick="() => _open = true">Open</button>

<Dialog Title="Welcome" @bind-Visible="_open" Options="DialogOptions.Default">
    <DialogBody>
        <p>Hello from Cirreum.</p>
    </DialogBody>
    <DialogButtons>
        <button class="btn btn-primary" @onclick="() => _open = false">OK</button>
    </DialogButtons>
</Dialog>

@code {
    private bool _open;
}
```

---

## Dialog Content

A `Dialog` without `Options` is drawn in the page, like a card. Pass `DialogOptions.Default`, or another set such as
`DialogOptions.AsModal`, for a dialog that opens over the page.

The dialog draws the title bar, and anything you put inside it goes under the title. With the `DialogTitle` fragment
for a title of your own, name the content `DialogContent`:

```razor
<Dialog @bind-Visible="_open">
    <DialogTitle><h5 class="dialog-title">Report <span class="badge text-bg-info">new</span></h5></DialogTitle>
    <DialogContent>
        ...
    </DialogContent>
</Dialog>
```

These components lay out the usual parts of a dialog. They are optional, and take any other attributes, such as `class`:

| Component       | Lays out                                                                        |
|-----------------|---------------------------------------------------------------------------------|
| `DialogBody`    | Padded content. In a scrollable dialog, this is the part that scrolls.          |
| `DialogButtons` | A row of buttons aligned to the right.                                          |
| `DialogFooter`  | A footer bar. `Transparent` shows it without a background.                      |

They render a `div` with the class `dialog-body`, `dialog-buttons` or `dialog-footer`, which you can also write
yourself. A title in your own `DialogTitle` takes the class `dialog-title` to look like the built-in one.

A component opened through `IDialogService` gets the `Dialog` as a cascading parameter, to close it with a result:

```razor
<DialogBody>
    <p>Save the changes?</p>
</DialogBody>
<DialogButtons>
    <button class="btn btn-primary" @onclick="() => Dialog.OkAsync()">Save</button>
    <button class="btn btn-secondary" @onclick="() => Dialog.CancelAsync()">Cancel</button>
</DialogButtons>

@code {
    [CascadingParameter]
    private Dialog Dialog { get; set; } = default!;
}
```

---

## Customizing Dialog Scrollable Margins

A dialog whose content scrolls keeps a margin above and below it, so a tall dialog stays clear of your app's header.
Its `DialogBody` scrolls inside the margins, while the title and the buttons stay. Content outside a `DialogBody`
does not scroll. Two CSS custom properties set them:

| Variable                            | Description                      | Default                          |
|-------------------------------------|----------------------------------|----------------------------------|
| `--dialog-scrollable-margin-top`    | Top margin in scrollable mode    | `4rem`                           |
| `--dialog-scrollable-margin-bottom` | Bottom margin in scrollable mode | `4rem`; `0.5rem` below 576px wide |

The dialog sets them on its own element, in scoped styles, so set yours in your stylesheet with a selector that is
more specific than `.dialog`:

```css
body .dialog.dialog-scrollable {
  --dialog-scrollable-margin-top: 80px;
  --dialog-scrollable-margin-bottom: 40px;
}
```

This applies to every scrollable dialog.

---

## Error Handling

The components handle only the failures they understand. Everything else reaches your application.

- **Your handlers.** An exception in a handler that you give to a component reaches the nearest `ErrorBoundary`, also when a
  script or a timer started the call. Catch what you expect inside the handler.
- **A component's script.** If it cannot be loaded, the error is logged and the component keeps showing its content, without
  the features that need the script.
- **Your own JavaScript calls.** The .NET 11 analyzer BL0016 asks for a `try`/`catch` around them. Follow it where the user
  should see something else when the call fails, and let the other errors reach your `ErrorBoundary`.

Put an `ErrorBoundary` around the body of your layout. Without one, an error ends in Blazor's global error message.

Dialogs and toasts that you open through `IDialogService` and `IToastService` do not belong to a page. One that breaks
closes, and the others stay open. Its error goes to Blazor's global error message, so the containers need no `ErrorBoundary`
of their own. The caller of a dialog also finds the error in the result:

```csharp
var result = await dialog.Result;
if (result.Failed) {
	// result.Error is the exception. It has already been reported.
}
```

Content that you write inline in a page is different: an error in a handler that belongs to the page reaches the
`ErrorBoundary` around the page.

---

## Rendering on the Server First

The components are built for standalone WebAssembly. They also render in a Blazor Web App that renders a page on the server
and then hands it to WebAssembly (`InteractiveWebAssembly` with prerendering). Interactive Server and Auto are not
supported.

- **Nothing responds until WebAssembly has started.** The server's HTML shows the content; clicks, menus, sorting and
  scripts start working after the hand-over.
- **Your page runs twice:** once on the server and once in the browser. A page that loads its data in
  `OnInitializedAsync` loads it again, and a grid shows as loading over rows that are already there. Mark the data with
  `[PersistentState]` and load only when it was not restored:

```razor
@code {
	[PersistentState]
	public Customer[]? Customers { get; set; }

	private bool isLoading = true;

	protected override async Task OnInitializedAsync() {
		if (Customers is null) {
			Customers = await LoadCustomersAsync();
		}
		isLoading = false;
	}
}
```

- **`DataGrid` columns can change width when its script starts.** The script widens a column that is narrower than its
  header, or than its `MinWidth`, and takes the room from the others. A standalone app does this before the grid is seen;
  after a server render it happens about a second after the page appears. Give columns widths that fit their headers to
  avoid it.

---

## Components

### Layout & Navigation

- `Accordion`, `AccordionItem`
- `Collapse`, `CollapseCard`
- `Tabs`, `Tab`, `TabPanel`, `TabsFooter`
- `NavList` and its items (`NavListItemLink`, `NavListItemButton`, `NavListDropdownButton`, ...)
- `TreeView`
- `ScrollToTop`

### Inputs & Selectors

- `Checkbox`
- `Switch`
- `RadioGroup`, `Radio`
- `MultipleSelector`
- `TextSearch`
- `FileSelector`
- `CopyToClipboardButton`

### Menus & Dropdowns

- `DropdownButton` and its items (`DropdownItemButton`, `DropdownItemHeader`, `DropdownItemDivider`, ...)
- `Menu`, `MenuItem`, `MenuHeader`, `MenuDivider`, `MenuText`
- `ContextMenuButton`, `ContextMenuLink`

### Feedback & Overlays

- `Dialog`, with `DialogBody`, `DialogButtons` and `DialogFooter`, and dialogs opened from code through `IDialogService`
- `AlertPrompt`, `QuestionPrompt`
- Toasts, through `IToastService`
- `Popover`
- `Tooltip`
- `Progress`
- Spinners: `SpinnerContainer`, `SpinnerChooser`, and `CircleSpinner`, `WaveSpinner` and the others

### Data Display

- `DataGrid`, with `DataGridColumn`, `DataGridSearch` and `DataGridColumnChooser`
- `CounterBadge`
- `ContentLoader`

### Behavior

- `FocusTrap`
- `ScrollbarBehavior`

### Services

- `IDialogService`, `IToastService`, `IMenuService`
- `IBreakpointMonitor`, which reports the Bootstrap breakpoint as the window resizes
- `IClickDetectorService`, which reports clicks outside an element

### Authentication Helpers

- `LoginButton`
- `RedirectToLogin`
- `RedirectToUnauthorized`
- `ClientAuthenticationView`

---

## Roadmap

- Full documentation website  
- Interactive live demo gallery  
- Cirreum icon pack  
- Advanced DataGrid extensions  
- Theme builder UI  
- A11y enhancements across all components  

---

## About Cirreum

Cirreum.Components.WebAssembly is part of the larger **Cirreum application framework**, a modern .NET ecosystem focused on simplicity, layered design, and production-ready patterns across:

- Authorization  
- Messaging  
- Conductor (dispatcher)  
- Hosting  
- Configuration  
- Diagnostics  
- Client behavior  

---

**Cirreum Foundation Framework**  
*Layered simplicity for modern .NET*