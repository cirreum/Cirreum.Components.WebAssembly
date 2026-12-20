namespace Cirreum.Components.Tests;

using Microsoft.Extensions.DependencyInjection;

/// <summary>
/// Dialogs opened by the service stay what they are while others close, and an inline dialog follows its parameters.
/// </summary>
public sealed class DialogTests : ComponentTestContext {

	[Fact]
	public async Task Closing_a_lower_dialog_leaves_the_ones_above_it_as_they_are() {
		var container = this.Render<DialogContainer>();
		var lower = await container.InvokeAsync(() => this.Dialogs.ShowModal(typeof(AlertPrompt), "Lower"));
		await container.InvokeAsync(() => this.Dialogs.ShowModal(typeof(AlertPrompt), "Upper"));
		var upper = container.FindComponents<Dialog>()[1].Instance;

		await container.InvokeAsync(() => lower.Close());
		await lower.Result.WaitAsync(TimeSpan.FromSeconds(3));

		container.FindComponents<Dialog>().Should().ContainSingle()
			.Which.Instance.Should().BeSameAs(upper);
	}

	[Fact]
	public void An_inline_dialog_shows_and_hides_when_Visible_changes() {
		var dialog = this.Render<Dialog>(p => p
			.Add(d => d.Options, DialogOptions.AsModal)
			.Add(d => d.Visible, false));

		dialog.Render(p => p.Add(d => d.Visible, true));
		var shown = IsShown(dialog);
		dialog.Render(p => p.Add(d => d.Visible, false));

		shown.Should().BeTrue();
		IsShown(dialog).Should().BeFalse();
	}

	[Fact]
	public async Task An_inline_dialog_closed_by_the_user_stays_closed_when_the_page_redraws() {
		var dialog = this.Render<Dialog>(p => p
			.Add(d => d.Options, DialogOptions.AsModal)
			.Add(d => d.Visible, true)
			.Add(d => d.Title, "Title"));
		await dialog.Find(".btn-close").ClickAsync(new());

		dialog.Render(p => p.Add(d => d.Visible, true));

		IsShown(dialog).Should().BeFalse();
	}

	[Fact]
	public void An_inline_dialog_shows_a_new_title_icon_width_and_size() {
		var dialog = this.Render<Dialog>(p => p
			.Add(d => d.Options, DialogOptions.AsModal)
			.Add(d => d.Visible, true)
			.Add(d => d.Title, "One"));

		dialog.Render(p => p
			.Add(d => d.Title, "Two")
			.Add(d => d.TitleIcon, "bi bi-star")
			.Add(d => d.Width, "300px")
			.Add(d => d.Size, DialogSize.Large));

		dialog.Find(".dialog-title").TextContent.Trim().Should().Be("Two");
		dialog.FindAll(".dialog-title i.bi-star").Should().ContainSingle();
		dialog.Find("[role=dialog]").GetAttribute("style").Should().Contain("width: 300px");
		dialog.Find(".dialog-container").ClassList.Should().Contain("dialog-lg");
	}

	[Fact]
	public async Task A_title_set_by_the_content_stays_when_the_page_redraws() {
		var dialog = this.Render<Dialog>(p => p
			.Add(d => d.Options, DialogOptions.AsModal)
			.Add(d => d.Visible, true)
			.Add(d => d.Title, "One"));
		await dialog.InvokeAsync(() => dialog.Instance.SetTitle("Set"));

		dialog.Render(p => p.Add(d => d.Title, "One"));

		dialog.Find(".dialog-title").TextContent.Trim().Should().Be("Set");
	}

	private IDialogService Dialogs => this.Services.GetRequiredService<IDialogService>();

	private static bool IsShown(IRenderedComponent<Dialog> dialog) =>
		!dialog.Find(".dialog-container").ClassList.Contains("d-none");

}
