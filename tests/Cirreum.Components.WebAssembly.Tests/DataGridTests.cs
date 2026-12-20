namespace Cirreum.Components.Tests;

public sealed class DataGridTests : ComponentTestContext {

	private static readonly List<Person> People = [new(1, "Ben", 30, "Oslo"), new(2, "Ann", 50), new(3, "Cat", 40, "Rome")];

	[Fact]
	public void Rows_are_shown_in_the_order_of_the_data() {
		var grid = this.RenderGrid();

		Names(grid).Should().Equal("Ben", "Ann", "Cat");
	}

	[Fact]
	public void Choosing_a_header_sorts_by_it_and_choosing_it_again_reverses() {
		var grid = this.RenderGrid();

		grid.FindAll("th .sortable")[0].Click();
		var first = Names(grid);
		grid.FindAll("th .sortable")[0].Click();
		var second = Names(grid);

		first.Order().Should().Equal("Ann", "Ben", "Cat");
		first.Should().BeInAscendingOrder();
		second.Should().BeInDescendingOrder();
	}

	[Fact]
	public void An_open_row_stays_open_when_the_page_redraws_with_the_same_data() {
		var grid = this.RenderGrid();
		grid.Find(".row-detail-toggle-cell button").Click();

		grid.Render(p => p.Add(g => g.Data, People));

		grid.Find("p.detail").TextContent.Should().Be("Ben");
	}

	[Theory]
	[InlineData("NotEqualTo")]
	[InlineData("DoesNotContain")]
	public void A_filter_that_excludes_a_value_keeps_the_rows_without_one(string operation) {
		var grid = this.RenderGrid();
		grid.FindAll(".filterable")[2].Click();
		grid.Find("select[title*='filter operation']").Change(operation);
		grid.Find("input[title=City]").Change("Oslo");

		grid.Find("button[title='apply...']").Click();

		Names(grid).Should().Equal("Ann", "Cat");
	}

	private IRenderedComponent<PeopleGrid> RenderGrid() =>
		this.Render<PeopleGrid>(p => p.Add(g => g.Data, People));

	private static List<string> Names(IRenderedComponent<PeopleGrid> grid) =>
		[.. grid.FindAll("tbody tr")
			.Select(row => People.Single(p => row.TextContent.Contains(p.Name)).Name)];

}
