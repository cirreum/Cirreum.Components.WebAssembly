namespace Cirreum.Components.Tests;

using Microsoft.AspNetCore.Components.Web;

public sealed class TooltipTests : ComponentTestContext {

	private static readonly PointerEventArgs Mouse = new() { PointerType = "mouse" };

	[Theory]
	[InlineData(0)]
	[InlineData(99)]
	public void A_short_delay_shows_it_at_once(int delay) {
		var tooltip = this.Render<Tooltip>(p => p
			.Add(t => t.Title, "Title")
			.Add(t => t.TooltipSectionName, "")
			.Add(t => t.Delay, delay)
			.AddChildContent("Hover"));

		tooltip.Find("span").PointerEnter(Mouse);

		tooltip.Find("[role=tooltip]").ClassList.Should().Contain("show");
	}

	[Fact]
	public void The_title_is_text() {
		var tooltip = this.Render<Tooltip>(p => p
			.Add(t => t.Title, "<b>Bold</b>")
			.Add(t => t.TooltipSectionName, "")
			.Add(t => t.ShowOnFocus, true)
			.AddChildContent("Hover"));

		tooltip.Find("span").FocusIn();

		tooltip.Find(".tooltip-inner").TextContent.Trim().Should().Be("<b>Bold</b>");
	}

	[Fact]
	public void Without_a_container_there_is_no_tooltip_and_no_error() {
		var tooltip = this.Render<Tooltip>(p => p
			.Add(t => t.Title, "Title")
			.Add(t => t.ShowOnFocus, true)
			.AddChildContent("Hover"));

		tooltip.Find("span").FocusIn();

		// Placing an element that is not there fails in the browser.
		this.JSApp.DidNotReceiveWithAnyArgs().ShowPopperJS(default!);
		tooltip.Instance.IsOpen.Should().BeFalse();
	}

	[Fact]
	public void With_a_container_it_is_drawn_there() {
		var container = this.Render<TooltipContainer>();
		var tooltip = this.Render<Tooltip>(p => p
			.Add(t => t.Title, "Title")
			.Add(t => t.ShowOnFocus, true)
			.AddChildContent("Hover"));

		tooltip.Find("span").FocusIn();

		container.WaitForElement("[role=tooltip]").TextContent.Should().Contain("Title");
		this.JSApp.ReceivedWithAnyArgs(1).ShowPopperJS(default!);
	}

}
