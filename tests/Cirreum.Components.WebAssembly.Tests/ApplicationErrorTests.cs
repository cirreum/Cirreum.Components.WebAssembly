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
	public void From_a_key_on_a_context_menu_button() {
		var page = this.RenderPage("menu");

		// What the browser makes of Enter and Space.
		page.Find("button").Click(new MouseEventArgs { Detail = 0 });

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
	public void From_a_click_on_a_split_button() {
		var page = this.RenderPage("split");

		page.FindAll("button").Single(b => b.TextContent.Contains("Choose")).Click();

		AssertCaught(page);
	}

	[Fact]
	public void From_a_tooltip_that_opens() {
		var page = this.RenderPage("tooltip");

		page.Find(".tooltip-contents-container").FocusIn();

		AssertCaught(page);
	}

	[Fact]
	public void From_a_tree_node_that_expands() {
		var page = this.RenderPage("expand");

		page.Find(".expando").Click();

		AssertCaught(page);
	}

	[Fact]
	public void From_a_tree_node_that_collapses() {
		var page = this.RenderPage("collapse");
		page.Find(".expando").Click();
		page.FindAll("[role=treeitem] > div").Last().Click(new MouseEventArgs { Detail = 1 });

		page.Find(".expando").Click();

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

	[Theory]
	[InlineData("shown")]
	[InlineData("item")]
	[InlineData("selected")]
	[InlineData("hide")]
	[InlineData("hidden")]
	public async Task From_a_menu_that_is_drawn_outside_the_boundary(string source) {
		this.JSApp.GetViewportDimensions().Returns(new ElementDimensions { Width = 1000, Height = 1000 });
		this.JSApp.GetScrollPosition().Returns(new Coordinates());
		this.JSApp.GetBoundingClientRect(Arg.Any<string>()).Returns(new DomRect());
		var page = this.Render<FailingMenu>(p => p.Add(m => m.Source, source));

		await page.Find("button").ContextMenuAsync(new MouseEventArgs { PageX = 10, PageY = 10 });
		if (source != "shown") {
			await page.WaitForElement("[role=menuitem]").ClickAsync(new MouseEventArgs { Detail = 1 });
		}

		page.WaitForAssertion(() => page.Find("p.caught").TextContent.Should().Be("from the application"), TimeSpan.FromSeconds(3));
		page.WaitForAssertion(() => page.FindAll("[role=menu]").Should().BeEmpty());
	}

	private IRenderedComponent<FailingApplication> RenderPage(string source) =>
		this.Render<FailingApplication>(p => p.Add(a => a.Source, source));

	private static void AssertCaught(IRenderedComponent<FailingApplication> page) =>
		page.WaitForAssertion(() => page.Find("p.caught").TextContent.Should().Be("from the application"), TimeSpan.FromSeconds(3));

}
