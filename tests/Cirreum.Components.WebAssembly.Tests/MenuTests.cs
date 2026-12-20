namespace Cirreum.Components.Tests;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

/// <summary>
/// The menu is declared in a page and drawn by a container in the layout, so the two can go away at different times.
/// </summary>
public sealed class MenuTests : ComponentTestContext {

	private int _hidden;

	[Fact]
	public async Task Closing_a_menu_tells_the_page() {
		var (_, container) = await this.OpenMenuAsync();

		await container.Find("[role=menuitem]").ClickAsync(new MouseEventArgs { Detail = 1 });

		container.WaitForAssertion(() => container.FindAll("[role=menu]").Should().BeEmpty());
		container.WaitForAssertion(() => this._hidden.Should().Be(1));
	}

	[Fact]
	public async Task A_page_that_goes_away_takes_its_menu_along_and_is_not_called_again() {
		var (page, container) = await this.OpenMenuAsync();

		page.Render(p => p.Add(b => b.ChildContent, (RenderFragment?)null));

		container.WaitForAssertion(() => container.FindAll("[role=menu]").Should().BeEmpty());
		this._hidden.Should().Be(0);
	}

	[Theory]
	[InlineData(" ")]
	[InlineData("Enter")]
	public async Task Space_and_enter_choose_an_item(string key) {
		var (_, container) = await this.OpenMenuAsync();

		await container.Find("[role=menuitem]").PressAsync(key);

		container.WaitForAssertion(() => this._hidden.Should().Be(1));
	}

	[Fact]
	public async Task A_letter_goes_to_the_next_item_that_starts_with_it() {
		var (_, container) = await this.OpenMenuAsync();

		await container.FindAll("[role=menuitem]")[0].PressAsync("o");

		this.FocusCount.Should().BePositive();
		container.FindAll("[role=menuitem]")[1].GetAttribute("tabindex").Should().Be("0");
	}

	[Fact]
	public async Task A_letter_works_in_a_submenu_that_the_mouse_opened() {
		var (_, container) = await this.OpenMenuAsync();
		container.Find("li:has(ul)").MouseEnter();

		await container.Find("ul ul [role=menuitem]").PressAsync("b");

		this.FocusCount.Should().BePositive();
		container.FindAll("ul ul [role=menuitem]")[1].GetAttribute("tabindex").Should().Be("0");
	}

	private async Task<(IRenderedComponent<ErrorBoundary> Page, IRenderedComponent<MenuContainer> Container)> OpenMenuAsync() {
		this.JSApp.GetViewportDimensions().Returns(new ElementDimensions { Width = 1000, Height = 1000 });
		this.JSApp.GetScrollPosition().Returns(new Coordinates());
		this.JSApp.GetBoundingClientRect(Arg.Any<string>()).Returns(new DomRect());

		var container = this.Render<MenuContainer>();
		var page = this.Render<ErrorBoundary>(p => p.AddChildContent<ContextMenuButton>(b => b
			.Add(m => m.Content, "Menu")
			.Add(m => m.OnMenuHidden, () => { this._hidden++; })
			.AddChildContent<MenuItem>(i => i.Add(m => m.Label, "Item"))
			.AddChildContent<MenuItem>(i => i
				.Add(m => m.Label, "Others")
				.Add<MenuItem>(m => m.MenuItems, s => s.Add(m => m.Label, "Apple"))
				.Add<MenuItem>(m => m.MenuItems, s => s.Add(m => m.Label, "Banana")))));

		await page.Find("button").ContextMenuAsync(new MouseEventArgs { PageX = 10, PageY = 10 });
		container.WaitForElement("[role=menuitem]");
		return (page, container);
	}

}
