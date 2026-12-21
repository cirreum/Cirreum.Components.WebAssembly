namespace Cirreum.Components.Tests;

/// <summary>
/// Every column type has a filter that works, and a number filter reads what it writes.
/// </summary>
public sealed class DataGridFilterTests : ComponentTestContext {

	private static readonly List<Thing> Things = [
		new(1, Shade.Red, Guid.Parse("11111111-1111-1111-1111-111111111111"), new(2026, 1, 1), new(8, 0), TimeSpan.FromHours(1), 'a', 1.5, 1),
		new(2, null, Guid.Parse("22222222-2222-2222-2222-222222222222"), new(2026, 1, 2), new(9, 30), TimeSpan.FromHours(2), 'b', 2.5, 0),
		new(3, Shade.Green, Guid.Parse("33333333-3333-3333-3333-333333333333"), new(2026, 1, 3), new(10, 0), TimeSpan.FromHours(3), 'c', 3.5, 3),
	];

	[Theory]
	[InlineData("IsNull", new[] { "2" })]
	[InlineData("IsNotNull", new[] { "1", "3" })]
	public void Is_null_and_is_not_null_work_on_a_nullable_enum(string operation, string[] expected) {
		var grid = this.RenderThings("Shade");

		Filter(grid, operation);

		Ids(grid).Should().Equal(expected);
	}

	[Fact]
	public void An_enum_filter_keeps_the_rows_with_that_value() {
		var grid = this.RenderThings("Shade");

		grid.Find(".filterable").Click();
		grid.Find(".datagrid-filter-container select[title*='item']").Change("Green");
		grid.Find("button[title='apply...']").Click();

		Ids(grid).Should().Equal("3");
	}

	[Theory]
	[InlineData("Code", "22222222-2222-2222-2222-222222222222")]
	[InlineData("Day", "2026-01-02")]
	[InlineData("At", "09:30:00")]
	[InlineData("Length", "02:00:00")]
	[InlineData("Letter", "b")]
	public void A_column_of_another_type_has_a_filter_that_works(string field, string value) {
		var grid = this.RenderThings(field);

		Filter(grid, "EqualTo", value);

		Ids(grid).Should().Equal("2");
	}

	[Fact]
	public void A_number_filter_starts_with_values_the_number_input_can_read() {
		using var _ = new CultureScope("de-DE", "de-DE");
		var grid = this.RenderThings("Weight");

		grid.Find(".filterable").Click();

		grid.FindAll(".datagrid-filter-container input").Select(i => i.GetAttribute("value"))
			.Should().Equal("1.5", "3.5");
	}

	[Fact]
	public void A_number_filter_reads_a_fraction_under_any_culture() {
		using var _ = new CultureScope("de-DE", "de-DE");
		var grid = this.RenderThings("Weight");

		Filter(grid, "EqualTo", "2.5");

		Ids(grid).Should().Equal("2");
	}

	[Fact]
	public void A_blank_number_filter_filters_nothing() {
		var grid = this.RenderThings("Count");

		Filter(grid, "EqualTo", "");

		Ids(grid).Should().Equal("1", "2", "3");
	}

	[Fact]
	public void A_blank_value_removes_the_filter_that_was_there() {
		var grid = this.RenderThings("Count");
		Filter(grid, "EqualTo", "3");
		var filtered = Ids(grid);

		Filter(grid, "EqualTo", "");

		filtered.Should().Equal("3");
		Ids(grid).Should().Equal("1", "2", "3");
	}

	[Fact]
	public void A_date_only_filter_starts_at_the_first_and_last_dates() {
		var grid = this.RenderThings("Day");

		grid.Find(".filterable").Click();

		grid.FindAll(".datagrid-filter-container input").Select(i => i.GetAttribute("value"))
			.Should().Equal("2026-01-01", "2026-01-03");
	}

	private IRenderedComponent<DataGrid<Thing>> RenderThings(string field) =>
		this.Render<DataGrid<Thing>>(p => p
			.Add(g => g.Data, Things)
			.Add(g => g.ItemKey, (Func<Thing, object>)(x => x.Id))
			.AddChildContent<DataGridColumn<Thing>>(c => c
				.Add(x => x.Field, "Id")
				.Add(x => x.Filterable, false))
			.AddChildContent<DataGridColumn<Thing>>(c => c.Add(x => x.Field, field)));

	private static void Filter(IRenderedComponent<DataGrid<Thing>> grid, string operation, params string[] values) {
		grid.Find(".filterable").Click();
		grid.Find(".datagrid-filter-container select[title*='filter operation']").Change(operation);
		var inputs = grid.FindAll(".datagrid-filter-container input");
		for (var i = 0; i < values.Length; i++) {
			inputs[i].Change(values[i]);
		}
		grid.Find("button[title='apply...']").Click();
	}

	private static List<string> Ids(IRenderedComponent<DataGrid<Thing>> grid) =>
		[.. grid.FindAll("tbody tr[aria-rowindex]").Select(row => row.QuerySelector("td")!.TextContent.Trim())];

}
