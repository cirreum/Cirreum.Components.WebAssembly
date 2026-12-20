namespace Cirreum.Components.Tests;

using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;

/// <summary>
/// Dialogs and toasts are drawn by a container in the layout. One that breaks closes, its error is reported, and the
/// container and everything else in it stays.
/// </summary>
public sealed class ContainerErrorTests : ComponentTestContext {

	private readonly InvalidOperationException _error = new("from the application");

	[Theory]
	[InlineData(true)]
	[InlineData(false)]
	public async Task A_dialog_that_breaks_closes_and_hands_its_error_to_the_caller(bool atOnce) {
		var container = this.Render<DialogContainer>();

		var dialog = await this.BreakDialogAsync(container, atOnce);

		var result = await dialog.Result.WaitAsync(TimeSpan.FromSeconds(3));
		result.Failed.Should().BeTrue();
		result.Error.Should().BeSameAs(this._error);
		result.Cancelled.Should().BeTrue();
		result.Confirmed.Should().BeFalse();
		container.FindAll("[role=dialog]").Should().BeEmpty();
		await this.AssertReportedAsync();
	}

	[Fact]
	public async Task The_other_dialogs_stay_open_and_new_ones_can_be_opened() {
		var container = this.Render<DialogContainer>();
		var before = await container.InvokeAsync(() => this.Dialogs.ShowModal(typeof(AlertPrompt), "Before"));

		await this.BreakDialogAsync(container, atOnce: false);
		await container.InvokeAsync(() => this.Dialogs.ShowModal(typeof(AlertPrompt), "After"));

		before.Result.IsCompleted.Should().BeFalse();
		container.FindAll(".dialog-title").Select(t => t.TextContent.Trim()).Should().Equal("Before", "After");
	}

	[Fact]
	public async Task A_dialog_that_broke_no_longer_counts_as_open() {
		var container = this.Render<DialogContainer>();
		await this.BreakDialogAsync(container, atOnce: false);

		await container.InvokeAsync(() => this.Dialogs.ShowModal(typeof(AlertPrompt), "After"));

		container.FindAll(".dialog-overlay").Should().ContainSingle();
		container.FindAll(".dialog-overlay-nested").Should().BeEmpty();
	}

	[Fact]
	public async Task A_dialog_that_is_canceled_has_not_failed() {
		var container = this.Render<DialogContainer>();
		var dialog = await container.InvokeAsync(() => this.Dialogs.ShowModal(typeof(AlertPrompt), "Title"));

		await container.Find(".dialog-header .btn-close").ClickAsync(new MouseEventArgs());

		var result = await dialog.Result.WaitAsync(TimeSpan.FromSeconds(3));
		result.Cancelled.Should().BeTrue();
		result.Failed.Should().BeFalse();
		result.Error.Should().BeNull();
	}

	[Fact]
	public async Task A_toast_that_breaks_closes_and_the_others_stay() {
		var container = this.Render<ToastContainer>();
		var closed = 0;
		await container.InvokeAsync(() => this.Toasts.ShowInfo("Stays", "Stays", configure: o => o.DisableTimeout = true));
		await container.InvokeAsync(() => this.Toasts.ShowInfo("Breaks", "Breaks", configure: o => {
			o.DisableTimeout = true;
			o.OnClick = _ => throw this._error;
			o.OnClosed = _ => closed++;
		}));

		await ClickIgnoringAsync(container.FindAll(".toast").Single(t => t.TextContent.Contains("Breaks")));

		container.FindAll(".toast-title").Select(t => t.TextContent.Trim()).Should().Equal("Stays");
		closed.Should().Be(1);
		await this.AssertReportedAsync();
	}

	private IDialogService Dialogs => this.Services.GetRequiredService<IDialogService>();

	private IToastService Toasts => this.Services.GetRequiredService<IToastService>();

	private async Task<IDialogReference> BreakDialogAsync(IRenderedComponent<DialogContainer> container, bool atOnce) {
		var parameters = new ComponentParameters {
			{ nameof(FailingContent.Error), this._error },
			{ nameof(FailingContent.AtOnce), atOnce }
		};
		IDialogReference? dialog = null;
		try {
			await container.InvokeAsync(() => { dialog = this.Dialogs.ShowModal(typeof(FailingContent), "Breaks", parameters); });
		} catch (InvalidOperationException) {
			// The test renderer throws what an application would show as its global error.
		}
		if (atOnce is false) {
			await ClickIgnoringAsync(container.Find("button.fail"));
		}
		return dialog!;
	}

	private static async Task ClickIgnoringAsync(AngleSharp.Dom.IElement element) {
		try {
			await element.ClickAsync(new MouseEventArgs { Detail = 1 });
		} catch (InvalidOperationException) {
			// The test renderer throws what an application would show as its global error.
		}
	}

	private async Task AssertReportedAsync() =>
		(await this.Renderer.UnhandledException.WaitAsync(TimeSpan.FromSeconds(3))).Should().BeSameAs(this._error);

}
