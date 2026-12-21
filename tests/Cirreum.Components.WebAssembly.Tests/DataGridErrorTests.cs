namespace Cirreum.Components.Tests;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;

/// <summary>
/// Errors from the application's handlers reach its error boundary.
/// </summary>
public sealed class DataGridErrorTests : ComponentTestContext {

	private static readonly List<Person> People = [new(1, "Ben", 30), new(2, "Ann", 20)];

	[Fact]
	public void An_error_from_a_row_click_reaches_the_error_boundary() {
		var page = this.RenderGrid(g => g.Add(x => x.OnRowClicked, (Person _) => throw new InvalidOperationException("app")));

		page.Find("tbody tr[aria-rowindex]").Click(new MouseEventArgs { Detail = 1 });

		page.FindAll(".blazor-error-boundary").Should().HaveCount(1);
	}

	[Fact]
	public void An_error_from_a_row_double_click_reaches_the_error_boundary() {
		var page = this.RenderGrid(g => g.Add(x => x.OnRowDoubleClicked, (Person _) => throw new InvalidOperationException("app")));

		page.Find("tbody tr[aria-rowindex]").Click(new MouseEventArgs { Detail = 2 });

		page.FindAll(".blazor-error-boundary").Should().HaveCount(1);
	}

	[Fact]
	public void An_error_from_an_async_selection_handler_reaches_the_error_boundary() {
		var page = this.RenderGrid(g => g
			.Add(x => x.SelectionType, SelectionType.Single)
			.Add(x => x.SelectedItemsChanged, this.ThrowLater));

		page.Find("tbody tr[aria-rowindex]").Click(new MouseEventArgs { Detail = 1 });

		page.WaitForAssertion(() => page.FindAll(".blazor-error-boundary").Should().HaveCount(1));
	}

	[Fact]
	public async Task An_error_from_a_selection_made_with_the_keyboard_reaches_the_error_boundary() {
		var page = this.RenderGrid(g => g
			.Add(x => x.SelectionType, SelectionType.Multiple)
			.Add(x => x.SelectedItemsChanged, this.ThrowLater));

		await this.PressAsync(page, "HandleSelectAll");

		page.WaitForAssertion(() => page.FindAll(".blazor-error-boundary").Should().HaveCount(1));
	}

	// An instance method: a static one gives the callback no receiver.
	private async Task ThrowLater(List<Person> _) {
		await Task.Yield();
		throw new InvalidOperationException("app");
	}

	// The grid's script calls these methods for the keys it handles.
	private async Task PressAsync(IRenderedComponent<ErrorBoundary> page, string method) {
		var init = this.Module.ReceivedCalls().First(c => c.GetArguments().FirstOrDefault() as string == "initColumns");
		var options = ((object?[])init.GetArguments()[1]!)[1]!;
		var reference = options.GetType().GetProperty("keyDownHandler")!.GetValue(options)!;
		var handler = reference.GetType().GetProperty("Value")!.GetValue(reference)!;
		var result = page.InvokeAsync(() => handler.GetType().GetMethod(method)!.Invoke(handler, null));
		if (await result is Task task) {
			await task;
		}
	}

	private IRenderedComponent<ErrorBoundary> RenderGrid(Action<ComponentParameterCollectionBuilder<DataGrid<Person>>> configure) =>
		this.Render<ErrorBoundary>(p => p.AddChildContent<DataGrid<Person>>(g => {
			g.Add(x => x.Data, People)
				.Add(x => x.ItemKey, (Func<Person, object>)(x => x.Id))
				.AddChildContent<DataGridColumn<Person>>(c => c.Add(x => x.Field, "Name"));
			configure(g);
		}));

}
