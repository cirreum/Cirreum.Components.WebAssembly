namespace Cirreum.Components.Tests;

public sealed class TabsTests : ComponentTestContext {

	public TabsTests() {
		this.Module.Invoke<int[]>(default!, default).ReturnsForAnyArgs([0, 1]);
	}

	[Fact]
	public void Every_tab_has_a_header_and_the_first_is_selected() {
		var tabs = this.Render<TwoTabs>();

		Selected(tabs).Should().Equal(true, false);
	}

	[Fact]
	public void Choosing_a_tab_selects_it() {
		var tabs = this.Render<TwoTabs>();

		tabs.FindAll("[role=tab]")[1].Click();

		Selected(tabs).Should().Equal(false, true);
	}

	[Fact]
	public async Task A_resize_that_hides_no_tab_leaves_the_content_alone() {
		var page = this.Render<TabsWithGrid>();
		page.Find(".row-detail-toggle-cell button").Click();
		var reads = page.Instance.Reads;

		await page.InvokeAsync(() => page.FindComponent<Tabs>().Instance.HandleTabListScrolled([0, 1]));

		page.Instance.Reads.Should().Be(reads);
		page.FindAll("p.detail").Should().ContainSingle();
	}

	[Fact]
	public async Task A_resize_that_hides_a_tab_offers_it_and_a_later_one_takes_it_back() {
		var page = this.Render<TwoTabs>();
		var tabs = page.FindComponent<Tabs>();

		await page.InvokeAsync(() => tabs.Instance.HandleTabListScrolled([0]));
		var whenHidden = page.FindAll(".overflowed").Count;
		await page.InvokeAsync(() => tabs.Instance.HandleTabListScrolled([0, 1]));

		whenHidden.Should().BePositive();
		page.FindAll(".overflowed").Should().BeEmpty();
	}

	[Fact]
	public void Tabs_that_are_all_hidden_from_the_start_are_offered() {
		this.Module.Invoke<int[]>(default!, default).ReturnsForAnyArgs([]);

		var page = this.Render<TwoTabs>();

		page.WaitForAssertion(() => page.FindAll(".overflowed").Should().NotBeEmpty());
	}

	[Fact]
	public void A_tab_that_is_not_selected_says_so() {
		var tabs = this.Render<TwoTabs>();

		tabs.FindAll("[role=tab]").Select(t => t.GetAttribute("aria-selected")).Should().Equal("true", "false");
	}

	[Fact]
	public void A_tab_removed_by_the_page_leaves_with_its_content() {
		var page = this.Render<TabsWithOptional>();

		page.Render(p => p.Add(c => c.ShowSecond, false));

		Names(page).Should().Equal("First", "Third");
		page.FindAll("[role=tabpanel]").Should().HaveCount(2);
		page.FindAll("p.second").Should().BeEmpty();
	}

	[Fact]
	public void The_tabs_after_a_removed_tab_can_still_be_chosen() {
		var page = this.Render<TabsWithOptional>();
		page.Render(p => p.Add(c => c.ShowSecond, false));

		page.FindAll("[role=tab]")[1].Click();

		page.FindComponent<Tabs>().Instance.ActiveTabName.Should().Be("Third");
		page.FindAll("[role=tab]").Select(t => t.GetAttribute("aria-selected")).Should().Equal("false", "true");
	}

	[Fact]
	public void Removing_the_selected_tab_selects_the_one_that_takes_its_place() {
		var page = this.Render<TabsWithOptional>(p => p.Add(c => c.SecondActive, true));

		page.Render(p => p.Add(c => c.ShowSecond, false));

		page.FindComponent<Tabs>().Instance.ActiveTabName.Should().Be("Third");
		page.Instance.Changed.Should().Equal("Third");
		page.Find(".tab-pane.active p.third").Should().NotBeNull();
	}

	private static IEnumerable<string> Names(IRenderedComponent<TabsWithOptional> page) =>
		page.FindAll("[role=tab]").Select(t => t.TextContent.Trim());

	private static IEnumerable<bool> Selected(IRenderedComponent<TwoTabs> tabs) =>
		tabs.FindAll("[role=tab]").Select(t => t.GetAttribute("aria-selected") == "true");

}
