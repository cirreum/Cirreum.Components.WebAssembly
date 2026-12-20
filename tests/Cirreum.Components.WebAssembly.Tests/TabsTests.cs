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

	private static IEnumerable<bool> Selected(IRenderedComponent<TwoTabs> tabs) =>
		tabs.FindAll("[role=tab]").Select(t => t.GetAttribute("aria-selected") == "true");

}
