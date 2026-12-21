namespace Cirreum.Components.Tests;

/// <summary>
/// Columns added, removed, shown and hidden after the first render.
/// </summary>
public sealed class DataGridColumnChangeTests : ComponentTestContext {

	[Fact]
	public void A_column_added_later_shows_its_header_and_cells() {
		var host = this.Render<ColumnsHost>(p => p.Add(h => h.WithCity, false));

		host.Render(p => p.Add(h => h.WithCity, true));

		Headers(host).Should().Equal("Name", "Age", "City");
		Cells(host, 0).Should().Equal("Ben", "30", "Oslo");
	}

	[Fact]
	public void A_column_removed_later_leaves_the_grid() {
		var host = this.Render<ColumnsHost>();

		host.Render(p => p.Add(h => h.WithAge, false));

		Headers(host).Should().Equal("Name", "City");
		Cells(host, 0).Should().Equal("Ben", "Oslo");
	}

	[Fact]
	public void Removing_the_sorted_column_leaves_the_rows_unsorted() {
		var host = this.Render<ColumnsHost>();
		host.FindAll("th .sortable")[1].Click();
		var sorted = Names(host);

		host.Render(p => p.Add(h => h.WithAge, false));

		sorted.Should().Equal("Ann", "Ben", "Cat");
		Names(host).Should().Equal("Ben", "Ann", "Cat");
	}

	[Fact]
	public void Removing_a_filtered_column_removes_its_filter() {
		var host = this.Render<ColumnsHost>();
		host.FindAll(".filterable")[2].Click();
		host.Find(".datagrid-filter-container input").Change("Rome");
		host.Find("button[title='apply...']").Click();
		var filtered = Names(host);

		host.Render(p => p.Add(h => h.WithCity, false));

		filtered.Should().Equal("Ann");
		Names(host).Should().Equal("Ben", "Ann", "Cat");
	}

	[Fact]
	public void Visible_hides_and_shows_a_column_after_the_first_render() {
		var host = this.Render<ColumnsHost>();

		host.Render(p => p.Add(h => h.CityVisible, false));
		var hidden = Headers(host);
		host.Render(p => p.Add(h => h.CityVisible, true));

		hidden.Should().Equal("Name", "Age");
		Headers(host).Should().Equal("Name", "Age", "City");
	}

	[Fact]
	public void A_hidden_sorted_column_stops_sorting_and_sorts_again_when_shown() {
		var host = this.Render<ColumnsHost>();
		host.FindAll("th .sortable")[1].Click();

		host.Render(p => p.Add(h => h.AgeVisible, false));
		var whileHidden = Names(host);
		host.Render(p => p.Add(h => h.AgeVisible, true));

		whileHidden.Should().Equal("Ben", "Ann", "Cat");
		Names(host).Should().Equal("Ann", "Ben", "Cat");
		host.FindAll("th[aria-sort]").Select(th => th.GetAttribute("aria-sort")).Should().Contain("ascending");
	}

	[Fact]
	public void A_column_added_later_goes_after_the_others() {
		var host = this.Render<ColumnsHost>(p => p.Add(h => h.WithAge, false));

		host.Render(p => p.Add(h => h.WithAge, true));

		Headers(host).Should().Equal("Name", "City", "Age");
	}

	[Fact]
	public void The_column_chooser_lists_a_column_added_later() {
		var host = this.Render<ColumnsHost>(p => p.Add(h => h.WithCity, false));

		host.Render(p => p.Add(h => h.WithCity, true));
		host.Find("[title='choose columns...']").Click();

		Chosen(host).Should().Equal("Name", "Age", "City");
	}

	[Fact]
	public void The_column_chooser_drops_a_column_removed_later() {
		var host = this.Render<ColumnsHost>();

		host.Render(p => p.Add(h => h.WithAge, false));
		host.Find("[title='choose columns...']").Click();

		Chosen(host).Should().Equal("Name", "City");
	}

	[Fact]
	public void The_column_chooser_shows_a_later_change_to_visible() {
		var host = this.Render<ColumnsHost>();

		host.Render(p => p.Add(h => h.CityVisible, false));
		host.Find("[title='choose columns...']").Click();

		host.FindAll(".columns-chooser input[type='checkbox']").Select(c => c.HasAttribute("checked"))
			.Should().Equal(true, true, false);
	}

	private static List<string> Chosen(IRenderedComponent<ColumnsHost> host) =>
		[.. host.FindAll(".columns-chooser .form-check").Select(c => c.TextContent.Trim())];

	private static List<string> Headers(IRenderedComponent<ColumnsHost> host) =>
		[.. host.FindAll("thead th[role='columnheader']").Select(th => th.TextContent.Trim()).Where(t => t.Length > 0)];

	private static List<string> Cells(IRenderedComponent<ColumnsHost> host, int row) =>
		[.. host.FindAll("tbody tr[aria-rowindex]")[row].QuerySelectorAll("td").Select(td => td.TextContent.Trim())];

	private static List<string> Names(IRenderedComponent<ColumnsHost> host) =>
		[.. host.FindAll("tbody tr[aria-rowindex]").Select(row => row.QuerySelector("td")!.TextContent.Trim())];

}
