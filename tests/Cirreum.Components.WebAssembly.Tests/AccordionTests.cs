namespace Cirreum.Components.Tests;

/// <summary>
/// An item follows a change to <c>IsExpanded</c>, and keeps what the user chose while the page only redraws.
/// </summary>
public sealed class AccordionTests : ComponentTestContext {

	[Fact]
	public void A_later_change_to_IsExpanded_opens_and_closes_the_item() {
		var page = this.Render<TwoAccordionItems>();

		page.Render(p => p.Add(c => c.FirstExpanded, true));
		var opened = Expanded(page);
		page.Render(p => p.Add(c => c.FirstExpanded, false));

		opened.Should().Equal(true, false);
		Expanded(page).Should().Equal(false, false);
	}

	[Fact]
	public void An_item_the_user_opened_stays_open_when_the_page_redraws() {
		var page = this.Render<TwoAccordionItems>();
		page.FindAll(".accordion-button")[0].Click();

		page.Find("button.redraw").Click();

		Expanded(page).Should().Equal(true, false);
	}

	[Fact]
	public void Opening_an_item_by_its_parameter_closes_the_other_when_only_one_may_be_open() {
		var page = this.Render<TwoAccordionItems>(p => p
			.Add(c => c.ExpandMode, AccordionExpandMode.Single)
			.Add(c => c.FirstExpanded, true));

		page.Render(p => p.Add(c => c.SecondExpanded, true));

		Expanded(page).Should().Equal(false, true);
	}

	[Fact]
	public void A_removed_item_is_left_alone_when_the_others_close() {
		var page = this.Render<TwoAccordionItems>(p => p
			.Add(c => c.ExpandMode, AccordionExpandMode.Single)
			.Add(c => c.SecondExpanded, true));
		page.Render(p => p.Add(c => c.ShowSecond, false));

		var open = () => page.FindAll(".accordion-button")[0].Click();

		open.Should().NotThrow();
		Expanded(page).Should().Equal(true);
	}

	private static IEnumerable<bool> Expanded(IRenderedComponent<TwoAccordionItems> page) =>
		page.FindAll(".accordion-button").Select(b => b.GetAttribute("aria-expanded") == "true");

}
