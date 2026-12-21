namespace Cirreum.Components.Tests;

using Microsoft.AspNetCore.Components;

/// <summary>
/// A nested field whose parent is null, and the pager's layout script.
/// </summary>
public sealed class DataGridNestedFieldTests : ComponentTestContext {

	private static readonly List<Visit> Visits = [
		new(1, "A", new(2)),
		new(2, "B", null),
		new(3, "C", new(1)),
	];

	[Theory]
	[InlineData(false, new[] { "B", "C", "A" })]
	[InlineData(true, new[] { "A", "C", "B" })]
	public void Sorting_by_a_nested_field_puts_a_missing_parent_with_the_empty_values(bool descending, string[] expected) {
		var grid = this.RenderVisits();

		grid.FindAll("th .sortable")[1].Click();
		if (descending) {
			grid.FindAll("th .sortable")[1].Click();
		}

		Names(grid).Should().Equal(expected);
	}

	[Fact]
	public void A_nested_field_whose_parent_is_missing_shows_an_empty_cell() {
		var grid = this.RenderVisits();

		grid.FindAll("tbody tr[aria-rowindex]")[1].QuerySelectorAll("td")[1].TextContent.Trim().Should().BeEmpty();
	}

	[Fact]
	public void The_pager_layout_script_is_given_the_table_and_the_pager() {
		this.RenderVisits();

		var init = this.Module.ReceivedCalls().First(c => Name(c) == "initColumns");
		var footer = this.Module.ReceivedCalls().First(c => Name(c) == "addGridFooterResizer");

		var args = (object?[])footer.GetArguments()[1]!;
		args.Should().HaveCount(2);
		args[0].Should().Be(((object?[])init.GetArguments()[1]!)[0]);
		((ElementReference)args[1]!).Id.Should().NotBe(((ElementReference)args[0]!).Id);
	}

	private static string? Name(NSubstitute.Core.ICall call) => call.GetArguments().FirstOrDefault() as string;

	private IRenderedComponent<DataGrid<Visit>> RenderVisits() =>
		this.Render<DataGrid<Visit>>(p => p
			.Add(g => g.Data, Visits)
			.Add(g => g.ItemKey, (Func<Visit, object>)(v => v.Id))
			.AddChildContent<DataGridColumn<Visit>>(c => c.Add(x => x.Field, "Name"))
			.AddChildContent<DataGridColumn<Visit>>(c => c.Add(x => x.Field, "Place.Floor")));

	private static List<string> Names(IRenderedComponent<DataGrid<Visit>> grid) =>
		[.. grid.FindAll("tbody tr[aria-rowindex]").Select(row => row.QuerySelector("td")!.TextContent.Trim())];

}
