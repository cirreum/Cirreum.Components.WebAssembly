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

	[Fact]
	public async Task Opening_another_menu_does_not_keep_anything_of_the_first() {
		List<string> calls = [];
		this.PrepareToOpen();
		var container = this.Render<MenuContainer>();
		var first = this.Render<ContextMenuButton>(b => b
			.Add(m => m.OnItemSelected, (IMenuItem item) => calls.Add("first menu " + item.Value))
			.AddChildContent<MenuItem>(i => i
				.Add(m => m.Label, "One").Add(m => m.Value, "one").Add(m => m.OnClick, () => calls.Add("first item"))));
		var second = this.Render<ContextMenuButton>(b => b
			.Add(m => m.OnItemSelected, (IMenuItem item) => calls.Add("second menu " + item.Value))
			.AddChildContent<MenuItem>(i => i.Add(m => m.Label, "Two")));
		await first.Find("button").ContextMenuAsync(new MouseEventArgs { PageX = 10, PageY = 10 });
		container.WaitForElement("[role=menuitem]");

		await second.Find("button").ContextMenuAsync(new MouseEventArgs { PageX = 10, PageY = 10 });
		container.WaitForAssertion(() => container.Find("[role=menuitem]").TextContent.Trim().Should().Be("Two"));
		await container.Find("[role=menuitem]").ClickAsync(new MouseEventArgs { Detail = 1 });

		calls.Should().Equal("second menu ");
	}

	// The right-click that opens the second menu is also a click outside the first.
	[Fact]
	public async Task A_late_click_outside_the_first_menu_leaves_the_second_open() {
		List<Func<string, Task>> clickOutside = [];
		this.ClickDetector
			.When(d => d.Register(Arg.Any<string>(), Arg.Any<Func<string, Task>>(), Arg.Any<Func<string, Task>>(), Arg.Any<string[]>()))
			.Do(call => clickOutside.Add(call.ArgAt<Func<string, Task>>(1)));
		this.PrepareToOpen();
		var container = this.Render<MenuContainer>();
		var first = this.Render<ContextMenuButton>(b => b.AddChildContent<MenuItem>(i => i.Add(m => m.Label, "One")));
		var second = this.Render<ContextMenuButton>(b => b.AddChildContent<MenuItem>(i => i.Add(m => m.Label, "Two")));
		await first.Find("button").ContextMenuAsync(new MouseEventArgs { PageX = 10, PageY = 10 });
		container.WaitForAssertion(() => clickOutside.Should().HaveCount(1));
		await second.Find("button").ContextMenuAsync(new MouseEventArgs { PageX = 10, PageY = 10 });
		container.WaitForAssertion(() => clickOutside.Should().HaveCount(2));

		await container.InvokeAsync(() => clickOutside[0](second.Find("button").Id!));

		container.Find("[role=menuitem]").TextContent.Trim().Should().Be("Two");
	}

	[Theory]
	[InlineData(true)]
	[InlineData(false)]
	public async Task A_click_outside_brings_the_focus_back_unless_it_went_to_something_else(bool somethingHasFocus) {
		Func<string, Task>? clickOutside = null;
		this.ClickDetector
			.When(d => d.Register(Arg.Any<string>(), Arg.Any<Func<string, Task>>(), Arg.Any<Func<string, Task>>(), Arg.Any<string[]>()))
			.Do(call => clickOutside = call.ArgAt<Func<string, Task>>(1));
		var (page, container) = await this.OpenMenuAsync();
		container.WaitForAssertion(() => clickOutside.Should().NotBeNull());

		this.JSApp.GetBoundingClientRect(":focus").Returns(somethingHasFocus ? new DomRect() : null);

		await container.InvokeAsync(() => clickOutside!("other"));

		container.WaitForAssertion(() => this._hidden.Should().Be(1));
		this.JSApp.Received(somethingHasFocus ? 0 : 1).FocusElement(page.Find("button").Id!, true);
	}

	[Fact]
	public async Task Tab_goes_on_to_the_next_element() {
		var (page, container) = await this.OpenMenuAsync();
		var trigger = page.Find("button").Id!;

		await container.Find("[role=menuitem]").PressAsync("Tab");

		container.WaitForAssertion(() => this._hidden.Should().Be(1));
		this.JSApp.Received(1).FocusNextElement(false, true, trigger);
		this.JSApp.DidNotReceive().FocusElement(trigger, true);
	}

	[Fact]
	public async Task Choosing_an_item_brings_the_focus_back() {
		var (page, container) = await this.OpenMenuAsync();

		await container.Find("[role=menuitem]").PressAsync("Enter");

		container.WaitForAssertion(() => this.JSApp.Received().FocusElement(page.Find("button").Id!, true));
	}

	// The browser raises a click with a detail of 0 for a link that is activated with the keyboard.
	[Theory]
	[InlineData(0)]
	[InlineData(1)]
	public async Task A_link_reports_clicks_from_the_mouse_and_the_keyboard(long detail) {
		var clicks = 0;
		var link = this.Render<ContextMenuLink>(b => b.Add(m => m.OnClicked, () => { clicks++; }));

		await link.Find("a").ClickAsync(new MouseEventArgs { Detail = detail });

		clicks.Should().Be(1);
	}

	[Fact]
	public async Task A_disabled_link_goes_nowhere_and_does_nothing() {
		var clicks = 0;
		this.PrepareToOpen();
		var container = this.Render<MenuContainer>();
		var link = this.Render<ContextMenuLink>(b => b
			.Add(m => m.IsDisabled, true)
			.Add(m => m.OnClicked, () => { clicks++; })
			.AddChildContent<MenuItem>(i => i.Add(m => m.Label, "Item")));

		await link.Find("a").ClickAsync(new MouseEventArgs { Detail = 1 });
		await link.Find("a").ContextMenuAsync(new MouseEventArgs { PageX = 10, PageY = 10 });

		link.Find("a").HasAttribute("href").Should().BeFalse();
		clicks.Should().Be(0);
		container.FindAll("[role=menu]").Should().BeEmpty();
	}

	private void PrepareToOpen() {
		this.JSApp.GetViewportDimensions().Returns(new ElementDimensions { Width = 1000, Height = 1000 });
		this.JSApp.GetScrollPosition().Returns(new Coordinates());
		this.JSApp.GetBoundingClientRect(Arg.Any<string>()).Returns(new DomRect());
	}

	private async Task<(IRenderedComponent<ErrorBoundary> Page, IRenderedComponent<MenuContainer> Container)> OpenMenuAsync() {
		this.PrepareToOpen();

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
