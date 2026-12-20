# Cirreum.Components.WebAssembly v2 → v3 Migration

## Why v3

v3 is the package's move to .NET 11.

## Breaking Changes — Find/Replace Table

| Removed or changed | Replace with |
|---|---|
| `net10.0` | `net11.0`. A `net10.0` application stays on 2.x. |
| `async void` key handlers on `DropdownBase` and `ContextMenuBase` | The same methods, returning `Task`. Only the scripts call them. |
| `void HandleSplitButtonClicked()` on `DropdownBase` | The same method, returning `Task` |
| Markup in `Tooltip.Title` | `TitleTemplate` |
| `ContextMenuBase.HandleEnterOrSpace` | Nothing. The browser raises a click. |
| Two overloads for each color on `IToastService` | One, with an optional `configure`. Only your own implementation or a method group has to change. |
| `ToastContainer(ILogger, IToastService, NavigationManager)` | `ToastContainer(IToastService, NavigationManager)` |
| `ClickDetectorService(IJSRuntime)` | `ClickDetectorService(IJSRuntime, ILogger<ClickDetectorService>)` |

## Migration Walkthrough

1. **Target `net11.0`** and use the .NET 11 SDK.
2. **Check `DataGrid` columns that people filter with "not equal" or "does not contain".** Both now include the rows that
   have no value in that column. They left those rows out.
3. **Expect errors that used to be hidden.** An exception in a handler that you give to a context menu button or link, a
   tree view, a search box or a toast now reaches your `ErrorBoundary`. Catch what you expect inside the handler. Without an
   `ErrorBoundary`, the error goes to Blazor's global error message.
4. **Remove an `ErrorBoundary` around `DialogContainer` or `ToastContainer`,** if you have one. A dialog or toast that breaks
   now closes by itself. A boundary around the container would still remove the container and everything in it.
5. **Check `result.Failed`** where a caller should react to a dialog that broke. Code that checks `Cancelled` or `Confirmed`
   keeps working: a failed dialog counts as cancelled.
6. **Look for tooltips with markup in `Title`,** and move the markup to `TitleTemplate`. A title now shows its tags as text.
7. **Look for a `Delay` below 100 on a `Tooltip`, and a `Timeout` of zero on a toast.** The tooltip never showed and now shows
   at once. Use `IsEnabled="false"` to turn one off. The toast closed after the default time and now stays.
8. **Look at inline `Dialog`s that are given `Visible` without `@bind-Visible`.** A change to the value now shows or hides
   the dialog. It was ignored after the dialog started.

## What Didn't Change

- The components, their parameters and their appearance.
- `IJSAppModule` and the script modules.

## Downstream Package Impact

Every package and application that references `Cirreum.Components.WebAssembly` moves to `net11.0`.

`Cirreum.ExpressionBuilder` and `Cirreum.Storage.Browser` come with it at 2.0. Code that uses them directly follows their
own migration guides.

## See also

- [CHANGELOG.md](CHANGELOG.md)
