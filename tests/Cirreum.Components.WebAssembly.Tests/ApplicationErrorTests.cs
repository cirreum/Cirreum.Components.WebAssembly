namespace Cirreum.Components.Tests;

using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;

/// <summary>
/// An error in the application's own code is the application's to see. It has to reach its error boundary, whether the
/// component was called by Blazor, by a script or by a timer.
/// </summary>
public sealed class ApplicationErrorTests : ComponentTestContext {

	[Fact]
	public void From_a_click_on_a_context_menu_button() {
		var page = this.RenderPage("menu");

		page.Find("button").Click(new MouseEventArgs { Detail = 1 });

		AssertCaught(page);
	}

	[Fact]
	public async Task From_a_key_on_a_context_menu_button() {
		var page = this.RenderPage("menu");

		await page.FindComponent<ContextMenuButton>().Instance.HandleEnterOrSpace();

		AssertCaught(page);
	}

	[Fact]
	public async Task From_a_key_on_a_dropdown() {
		var page = this.RenderPage("dropdown");

		await page.FindComponent<DropdownButton<string>>().Instance.HandleArrowDownKey();

		AssertCaught(page);
	}

	[Fact]
	public void From_a_click_on_a_tree_node() {
		var page = this.RenderPage("tree");

		page.Find("[role=treeitem] > div").Click(new MouseEventArgs { Detail = 1 });

		AssertCaught(page);
	}

	[Fact]
	public void From_a_delayed_search() {
		var page = this.RenderPage("search");

		page.Find("input").Input("a");

		AssertCaught(page);
	}

	[Fact]
	public async Task From_a_closed_toast() {
		var page = this.RenderPage("toast");
		var toasts = this.Services.GetRequiredService<IToastService>();

		await page.InvokeAsync(() => toasts.ShowInfo("Hello", "Title", configure: o => o.OnClosed = _ => throw new InvalidOperationException("from the application")));
		page.Find("button[aria-label=Close]").Click();

		AssertCaught(page);
	}

	private IRenderedComponent<FailingApplication> RenderPage(string source) =>
		this.Render<FailingApplication>(p => p.Add(a => a.Source, source));

	private static void AssertCaught(IRenderedComponent<FailingApplication> page) =>
		page.WaitForAssertion(() => page.Find("p.caught").TextContent.Should().Be("from the application"), TimeSpan.FromSeconds(3));

}
