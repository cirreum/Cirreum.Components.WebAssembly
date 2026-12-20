namespace Cirreum.Components.Tests;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

public sealed class DropdownTests : ComponentTestContext {

	private Func<string, Task>? _clickOutside;

	public DropdownTests() {
		this.ClickDetector
			.When(d => d.Register(Arg.Any<string>(), Arg.Any<Func<string, Task>>(), Arg.Any<Func<string, Task>>(), Arg.Any<string[]>()))
			.Do(call => this._clickOutside = call.ArgAt<Func<string, Task>>(1));
	}

	[Fact]
	public async Task A_click_outside_closes_it_and_leaves_the_focus_where_the_user_clicked() {
		this.JSApp.GetBoundingClientRect(":focus").Returns(new DomRect());
		var page = this.RenderDropdown();
		page.Find("button").Click();

		await page.InvokeAsync(() => this._clickOutside!("other"));

		page.Find(".dropdown-menu").ClassList.Should().NotContain("show");
		this.ModuleCalls.Should().NotContain("RestoreFocusedElement");
	}

	[Fact]
	public async Task A_click_on_open_space_brings_the_focus_back() {
		this.JSApp.GetBoundingClientRect(":focus").Returns((DomRect?)null);
		var page = this.RenderDropdown();
		page.Find("button").Click();

		await page.InvokeAsync(() => this._clickOutside!(""));

		page.Find(".dropdown-menu").ClassList.Should().NotContain("show");
		this.ModuleCalls.Should().Contain("RestoreFocusedElement");
	}

	[Theory]
	[InlineData(true)]
	[InlineData(false)]
	public async Task Leaving_with_the_tab_key_does_not_bring_the_focus_back(bool forward) {
		var page = this.RenderDropdown();
		page.Find("button").Click();
		var dropdown = page.FindComponent<DropdownButton<string>>();
		var from = forward ? page.Find(".dropdown-item").Id! : page.Find("button").Id!;

		await page.InvokeAsync(() => dropdown.Instance.HandleTabKey(from, forward));

		page.Find(".dropdown-menu").ClassList.Should().NotContain("show");
		this.ModuleCalls.Should().NotContain("RestoreFocusedElement");
	}

	[Fact]
	public async Task Escape_brings_the_focus_back() {
		var page = this.RenderDropdown();
		page.Find("button").Click();

		await page.InvokeAsync(() => page.FindComponent<DropdownButton<string>>().Instance.HandleEscapeKey());

		this.ModuleCalls.Should().Contain("RestoreFocusedElement");
	}

	[Fact]
	public void A_second_click_while_the_show_handler_is_running_is_ignored() {
		var handler = new TaskCompletionSource();
		var shown = 0;
		var page = this.RenderDropdown(() => {
			shown++;
			return handler.Task;
		});

		page.Find("button").Click();
		page.Find("button").Click();
		handler.SetResult();

		page.WaitForAssertion(() => page.Find(".dropdown-menu").ClassList.Should().Contain("show"));
		shown.Should().Be(1);
		this.ClickDetector.ReceivedWithAnyArgs(1).Register(default!, default);
	}

	[Fact]
	public void A_show_handler_that_fails_does_not_block_the_next_click() {
		var fail = true;
		var page = this.RenderDropdown(() => fail ? throw new InvalidOperationException("show") : Task.CompletedTask);
		page.Find("button").Click();
		fail = false;
		page.InvokeAsync(page.Instance.Recover);

		page.Find("button").Click();

		page.Find(".dropdown-menu").ClassList.Should().Contain("show");
	}

	[Fact]
	public void One_that_is_removed_while_open_stops_listening_for_clicks() {
		var page = this.RenderDropdown();
		page.Find("button").Click();

		page.Render(p => p.Add(b => b.ChildContent, (RenderFragment?)null));

		this.ClickDetector.ReceivedWithAnyArgs(1).Unregister(default!);
	}

	private IRenderedComponent<ErrorBoundary> RenderDropdown(Func<Task>? onShow = null) =>
		this.Render<ErrorBoundary>(p => p.AddChildContent<DropdownButton<string>>(d => {
			d.Add(b => b.Text, "Choose");
			if (onShow is not null) {
				d.Add(b => b.OnDropdownShow, onShow);
			}
			d.AddChildContent<DropdownItemButton<string>>(i => i.Add(b => b.Value, "a").AddChildContent("A"));
		}));

}
