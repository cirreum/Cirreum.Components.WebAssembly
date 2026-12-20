namespace Cirreum.Components.Tests;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

public sealed class PopoverTests : ComponentTestContext {

	[Fact]
	public async Task One_that_is_removed_while_open_stops_listening_for_clicks() {
		var page = this.Render<ErrorBoundary>(p => p.AddChildContent<Popover>(o => o
			.Add(x => x.OnOutsideClicked, _ => Task.CompletedTask)));
		await page.InvokeAsync(page.FindComponent<Popover>().Instance.Open);
		this.ClickDetector.ReceivedWithAnyArgs(1).Register(default!, default);

		page.Render(p => p.Add(b => b.ChildContent, (RenderFragment?)null));

		this.ClickDetector.ReceivedWithAnyArgs(1).Unregister(default!);
	}

	[Fact]
	public async Task An_error_after_an_await_in_OnOpenChanged_reaches_the_boundary() {
		var page = this.Render<ErrorBoundary>(p => p
			.Add(b => b.ErrorContent, error => error.Message)
			.AddChildContent<Popover>(o => o.Add(x => x.OnOpenChanged, async _ => {
				await Task.Yield();
				throw new InvalidOperationException("open changed");
			})));

		await page.InvokeAsync(page.FindComponent<Popover>().Instance.Open);

		page.WaitForAssertion(() => page.Markup.Should().Contain("open changed"));
	}

}
