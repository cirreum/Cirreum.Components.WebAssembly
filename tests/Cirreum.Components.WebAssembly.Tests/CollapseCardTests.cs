namespace Cirreum.Components.Tests;

/// <summary>
/// The card turns as soon as its header is clicked, whatever the application does with the event.
/// </summary>
public sealed class CollapseCardTests : ComponentTestContext {

	[Fact]
	public void A_click_on_the_header_collapses_and_expands_the_card() {
		var card = this.Render<CollapseCard>(p => p.Add(c => c.Collapsable, true).AddChildContent("body"));
		AssertExpanded(card);

		card.Find("[role=presentation]").Click();
		AssertCollapsed(card);

		card.Find("[role=presentation]").Click();
		AssertExpanded(card);
	}

	[Fact]
	public async Task The_card_collapses_while_the_handler_of_the_application_is_still_running() {
		var handler = new TaskCompletionSource();
		var card = this.Render<CollapseCard>(p => p
			.Add(c => c.Collapsable, true)
			.Add(c => c.IsCollapsedChanged, (bool _) => handler.Task)
			.AddChildContent("body"));

		var click = card.Find("[role=presentation]").ClickAsync(new());

		click.IsCompleted.Should().BeFalse();
		AssertCollapsed(card);

		handler.SetResult();
		await click;
		AssertCollapsed(card);
	}

	[Fact]
	public void A_card_the_user_collapsed_stays_collapsed_when_the_page_redraws() {
		var page = this.Render<CardOnAPage>();
		page.Find("[role=presentation]").Click();

		page.Find("button.redraw").Click();

		AssertCollapsed(page.FindComponent<CollapseCard>());
	}

	[Fact]
	public void A_later_change_to_IsCollapsed_collapses_and_expands_the_card() {
		var page = this.Render<CardOnAPage>();

		page.Render(p => p.Add(c => c.IsCollapsed, true));
		AssertCollapsed(page.FindComponent<CollapseCard>());

		page.Render(p => p.Add(c => c.IsCollapsed, false));
		AssertExpanded(page.FindComponent<CollapseCard>());
	}

	private static void AssertCollapsed(IRenderedComponent<CollapseCard> card) {
		card.FindAll("i.bi-chevron-down").Should().ContainSingle();
		card.FindComponent<Collapse>().Instance.IsCollapsed.Should().BeTrue();
	}

	private static void AssertExpanded(IRenderedComponent<CollapseCard> card) {
		card.FindAll("i.bi-chevron-up").Should().ContainSingle();
		card.FindComponent<Collapse>().Instance.IsCollapsed.Should().BeFalse();
	}

}
