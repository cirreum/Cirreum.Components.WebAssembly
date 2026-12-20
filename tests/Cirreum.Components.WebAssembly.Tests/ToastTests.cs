namespace Cirreum.Components.Tests;

using Microsoft.Extensions.DependencyInjection;

public sealed class ToastTests : ComponentTestContext {

	[Fact]
	public async Task A_message_and_a_title_are_enough() {
		var container = this.Render<ToastContainer>();
		var toasts = this.Services.GetRequiredService<IToastService>();

		await container.InvokeAsync(() => toasts.ShowSuccess("Message", "Title"));

		container.Markup.Should().Contain("Message").And.Contain("Title");
	}

	[Fact]
	public async Task A_timeout_of_zero_keeps_the_toast_until_the_user_closes_it() {
		var container = this.Render<ToastContainer>(p => p.Add(c => c.Timeout, TimeoutDuration.FromMilliseconds(100)));
		var toasts = this.Services.GetRequiredService<IToastService>();

		await container.InvokeAsync(() => {
			toasts.Show("This one goes", "Title");
			toasts.Show("This one stays", "Title", configure: o => o.Timeout = TimeoutDuration.FromSeconds(0));
		});

		container.WaitForAssertion(() => container.Markup.Should().NotContain("This one goes"), TimeSpan.FromSeconds(5));
		await Task.Delay(300);
		container.Markup.Should().Contain("This one stays");
	}

}
