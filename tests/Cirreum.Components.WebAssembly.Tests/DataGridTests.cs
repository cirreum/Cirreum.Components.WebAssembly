namespace Cirreum.Components.Tests;

using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Components.Web;

/// <summary>
/// What the grid does today that has to keep working while it is fixed step by step.
/// </summary>
public sealed partial class DataGridTests : ComponentTestContext {

	private static readonly List<Person> People = [new(1, "Ben", 30, "Oslo"), new(2, "Ann", 50), new(3, "Cat", 40, "Rome")];

	private static readonly List<Person> Many = [
		.. Enumerable.Range(1, 25).Select(i => new Person(i, $"P{i:00}", 20 + i, i % 2 == 0 ? "Oslo" : "Rome"))
	];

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

	[Fact]
	public void The_detail_button_opens_and_closes_a_row() {
		var grid = this.RenderGrid();

		grid.Find(".row-detail-toggle-cell button").Click();
		var opened = grid.FindAll("p.detail").Select(p => p.TextContent).ToList();
		grid.Find(".row-detail-toggle-cell button").Click();

		opened.Should().Equal("Ben");
		grid.FindAll("p.detail").Should().BeEmpty();
	}

	[Fact]
	public void An_open_row_stays_open_when_new_data_has_the_same_rows() {
		var grid = this.RenderGrid();
		grid.Find(".row-detail-toggle-cell button").Click();

		grid.Render(p => p.Add(g => g.Data, People.ToList()));

		grid.FindAll("p.detail").Select(p => p.TextContent).Should().Equal("Ben");
	}

	[Fact]
	public void An_open_row_stays_with_its_item_when_the_rows_are_sorted() {
		var grid = this.RenderGrid();
		grid.Find(".row-detail-toggle-cell button").Click();

		grid.FindAll("th .sortable")[0].Click();

		grid.FindAll("p.detail").Select(p => p.TextContent).Should().Equal("Ben");
		grid.Find("tr.row-detail").PreviousElementSibling!.TextContent.Should().Contain("Ben");
	}

	[Fact]
	public void An_open_row_whose_item_leaves_the_data_is_closed_when_it_comes_back() {
		var grid = this.RenderGrid();
		grid.Find(".row-detail-toggle-cell button").Click();

		grid.Render(p => p.Add(g => g.Data, People.Skip(1).ToList()));
		grid.Render(p => p.Add(g => g.Data, People.ToList()));

		grid.FindAll("p.detail").Should().BeEmpty();
	}

	[Fact]
	public void Changing_page_closes_the_open_rows() {
		var grid = this.RenderPaged(Many, p => p
			.AddChildContent<DataGridDetailTemplate<Person>>(t => t
				.Add(d => d.ChildContent, (Person person) => $"<p class=\"detail\">{person.Name}</p>")));
		grid.Find(".row-detail-toggle-cell button").Click();
		var opened = grid.FindAll("p.detail").Count;

		grid.Find("li.next button").Click();
		grid.Find("li.previous button").Click();

		opened.Should().Be(1);
		grid.FindAll("p.detail").Should().BeEmpty();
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

	[Fact]
	public void The_default_sort_column_sorts_the_first_rows() {
		var grid = this.RenderDefaultSorted(descending: true);

		RowNames(grid).Should().Equal(Expected(16, 25).Reverse());
	}

	[Fact]
	public void Sorting_by_another_column_sticks_when_the_default_sort_column_has_a_template() {
		var grid = this.RenderDefaultSorted(descending: true);

		grid.FindAll("th .sortable")[0].Click();
		grid.Render(p => p.Add(g => g.Data, Many));

		RowNames(grid).Should().Equal(Expected(1, 10));
		grid.FindAll("th[aria-sort]").Select(th => th.GetAttribute("aria-sort"))
			.Should().Equal("ascending", "none");
	}

	[Fact]
	public void The_default_sort_column_can_go_back_to_ascending() {
		var grid = this.RenderDefaultSorted(descending: true);

		grid.FindAll("th .sortable")[1].Click();
		grid.Render(p => p.Add(g => g.Data, Many));

		RowNames(grid).Should().Equal(Expected(1, 10));
		grid.FindAll("th[aria-sort]").Select(th => th.GetAttribute("aria-sort"))
			.Should().Equal("none", "ascending");
	}

	[Fact]
	public void The_first_page_shows_the_page_size_and_counts_every_row() {
		var grid = this.RenderPaged(Many);

		RowNames(grid).Should().Equal(Expected(1, 10));
		PageSummary(grid).Should().Be("Showing1-10of25items");
	}

	[Fact]
	public void Next_and_a_page_number_show_their_rows() {
		var grid = this.RenderPaged(Many);

		grid.Find("li.next button").Click();
		var second = RowNames(grid);
		grid.Find("li[title='Page 3'] button").Click();

		second.Should().Equal(Expected(11, 20));
		RowNames(grid).Should().Equal(Expected(21, 25));
		PageSummary(grid).Should().Be("Showing21-25of25items");
		grid.Find("li.next button").HasAttribute("disabled").Should().BeTrue();
	}

	[Fact]
	public void Previous_is_disabled_on_the_first_page() {
		var grid = this.RenderPaged(Many);

		grid.Find("li.previous button").HasAttribute("disabled").Should().BeTrue();
	}

	[Fact]
	public async Task SetPage_shows_that_page() {
		var grid = this.RenderPaged(Many);

		await grid.InvokeAsync(() => grid.Instance.SetPage(3));

		grid.Instance.Page.Should().Be(3);
		RowNames(grid).Should().Equal(Expected(21, 25));
	}

	[Fact]
	public void Choosing_a_page_size_shows_that_many_rows() {
		var grid = this.RenderPaged(Many);

		grid.FindAll(".datagrid-footer .dropdown-item").Single(b => b.TextContent.Trim() == "25").Click();

		RowNames(grid).Should().Equal(Expected(1, 25));
		grid.Instance.PageSize.Should().Be(25);
	}

	[Fact]
	public void A_grid_that_is_not_pageable_shows_every_row_and_no_pager() {
		var grid = this.RenderPaged(Many, p => p.Add(g => g.Pageable, false));

		RowNames(grid).Should().HaveCount(25);
		grid.FindAll(".datagrid-footer").Should().BeEmpty();
	}

	[Fact]
	public void Sorting_orders_every_page_not_only_the_one_shown() {
		var grid = this.RenderPaged(Many);

		grid.FindAll("th .sortable")[1].Click();
		grid.FindAll("th .sortable")[1].Click();

		RowNames(grid).Should().Equal(Expected(16, 25).Reverse());
	}

	[Fact]
	public void Searching_keeps_the_rows_that_contain_the_text_and_clearing_brings_back_the_rest() {
		var grid = this.RenderPaged(Many);

		Search(grid, "P2");
		grid.WaitForAssertion(() => RowNames(grid).Should().Equal(Expected(20, 25)));
		var found = PageSummary(grid);
		Search(grid, "");

		found.Should().Be("Showing1-6of6items");
		grid.WaitForAssertion(() => RowNames(grid).Should().Equal(Expected(1, 10)));
	}

	[Fact]
	public void A_click_selects_one_row_in_single_selection() {
		List<Person> selected = [];
		List<List<Person>> raised = [];
		var grid = this.RenderPaged(Many, p => p
			.Add(g => g.SelectionType, SelectionType.Single)
			.Add(g => g.SelectedItems, selected)
			.Add(g => g.SelectedItemsChanged, (List<Person> items) => raised.Add([.. items])));

		ClickRow(grid, 1);
		ClickRow(grid, 2);

		selected.Select(p => p.Name).Should().Equal("P03");
		raised.Select(items => items.Single().Name).Should().Equal("P02", "P03");
		grid.FindAll("tbody tr.table-active").Should().ContainSingle()
			.Which.GetAttribute("aria-selected").Should().Be("true");
	}

	[Fact]
	public void Control_click_unselects_the_selected_row_in_single_selection() {
		List<Person> selected = [];
		var grid = this.RenderPaged(Many, p => p
			.Add(g => g.SelectionType, SelectionType.Single)
			.Add(g => g.SelectedItems, selected));

		ClickRow(grid, 1);
		ClickRow(grid, 1, ctrl: true);

		selected.Should().BeEmpty();
	}

	[Fact]
	public void Shift_click_selects_a_range_and_control_click_adds_a_row_in_multiple_selection() {
		List<Person> selected = [];
		var grid = this.RenderPaged(Many, p => p
			.Add(g => g.SelectionType, SelectionType.Multiple)
			.Add(g => g.SelectedItems, selected));

		ClickRow(grid, 0);
		ClickRow(grid, 2, shift: true);
		ClickRow(grid, 4, ctrl: true);

		selected.Select(p => p.Name).Should().Equal("P01", "P02", "P03", "P05");
		grid.FindAll("tbody tr.table-active").Should().HaveCount(4);
	}

	[Fact]
	public void A_click_selects_nothing_without_a_selection_type() {
		List<Person> selected = [];
		var grid = this.RenderPaged(Many, p => p.Add(g => g.SelectedItems, selected));

		ClickRow(grid, 0);

		selected.Should().BeEmpty();
		grid.FindAll("tbody tr.table-active").Should().BeEmpty();
	}

	[Fact]
	public async Task SelectAll_selects_the_rows_on_the_page_and_UnselectAll_clears_them() {
		List<Person> selected = [];
		var grid = this.RenderPaged(Many, p => p
			.Add(g => g.SelectionType, SelectionType.Multiple)
			.Add(g => g.SelectedItems, selected));

		await grid.InvokeAsync(grid.Instance.SelectAll);
		var all = selected.Select(p => p.Name).ToList();
		await grid.InvokeAsync(grid.Instance.UnselectAll);

		all.Should().Equal(Expected(1, 10));
		selected.Should().BeEmpty();
	}

	[Fact]
	public void A_click_and_a_double_click_reach_the_row_handlers() {
		List<string> clicked = [];
		List<string> doubleClicked = [];
		var grid = this.RenderPaged(Many, p => p
			.Add(g => g.OnRowClicked, (Person person) => clicked.Add(person.Name))
			.Add(g => g.OnRowDoubleClicked, (Person person) => doubleClicked.Add(person.Name)));

		ClickRow(grid, 1);
		grid.FindAll("tbody tr")[3].Click(new MouseEventArgs { Detail = 2 });

		clicked.Should().Equal("P02");
		doubleClicked.Should().Equal("P04");
	}

	[Fact]
	public void A_double_click_opens_the_row_details() {
		var grid = this.RenderGrid();

		grid.FindAll("tbody tr")[1].Click(new MouseEventArgs { Detail = 2 });

		grid.Find("p.detail").TextContent.Should().Be("Ann");
	}

	[Fact]
	public void An_empty_list_shows_the_empty_message_or_the_template() {
		var plain = this.RenderPaged([]);
		var templated = this.RenderPaged([], p => p
			.AddChildContent<DataGridEmptyDataTemplate<Person>>(t => t.AddChildContent("Nobody yet")));

		plain.Find("tbody").TextContent.Trim().Should().Be("No records to display");
		templated.Find("tbody").TextContent.Trim().Should().Be("Nobody yet");
	}

	[Fact]
	public void The_refresh_button_shows_the_data_the_application_loads() {
		var host = this.Render<RefreshHost>();

		host.Find("button[title='refresh data...']").Click();

		host.WaitForAssertion(() => FirstCells(host).Should().Equal("Cat", "Dan", "Eve"));
		host.Instance.Refreshing.Should().Equal(true, false);
	}

	[Fact]
	public async Task RefreshAsync_shows_a_list_the_application_changed_in_place() {
		var host = this.Render<RefreshHost>();

		host.Instance.People.Add(new(9, "Zed", 99));
		await host.InvokeAsync(() => host.Instance.Grid!.RefreshAsync());

		FirstCells(host).Should().Equal("Ben", "Ann", "Zed");
	}

	private static List<string> FirstCells(IRenderedComponent<RefreshHost> host) =>
		[.. host.FindAll("tbody tr[aria-rowindex]").Select(row => row.QuerySelector("td")!.TextContent.Trim())];

	[Fact]
	public void While_loading_the_grid_shows_the_loading_template_and_then_the_rows() {
		var grid = this.RenderPaged(Many, p => p.Add(g => g.IsLoading, true));

		var loading = grid.FindAll(".loading-template").Count;
		var rowsWhileLoading = RowNames(grid).Count;
		grid.Render(p => p.Add(g => g.IsLoading, false));

		loading.Should().Be(1);
		rowsWhileLoading.Should().Be(0);
		grid.FindAll(".loading-template").Should().BeEmpty();
		RowNames(grid).Should().Equal(Expected(1, 10));
	}

	[Fact]
	public void The_title_is_shown() {
		var grid = this.RenderPaged(Many, p => p.Add(g => g.Title, "People"));

		grid.Find(".datagrid-title-default").TextContent.Should().Be("People");
	}

	[Fact]
	public void A_column_that_is_not_visible_has_no_header_and_no_cells() {
		var grid = this.Render<DataGrid<Person>>(p => p
			.Add(g => g.Data, Many)
			.Add(g => g.ItemKey, (Func<Person, object>)(x => x.Id))
			.AddChildContent<DataGridColumn<Person>>(c => c.Add(x => x.Field, "Name"))
			.AddChildContent<DataGridColumn<Person>>(c => c
				.Add(x => x.Field, "City")
				.Add(x => x.Visible, false)));

		grid.FindAll("thead th").Should().ContainSingle();
		grid.FindAll("tbody tr")[0].QuerySelectorAll("td").Should().ContainSingle();
	}

	[Fact]
	public void A_grid_whose_columns_are_all_hidden_says_so() {
		var grid = this.Render<DataGrid<Person>>(p => p
			.Add(g => g.Data, Many)
			.Add(g => g.ItemKey, (Func<Person, object>)(x => x.Id))
			.AddChildContent<DataGridColumn<Person>>(c => c
				.Add(x => x.Field, "Name")
				.Add(x => x.Visible, false)));

		grid.Find("tbody").TextContent.Trim().Should().Be("No columns to display...");
	}

	[Theory]
	[InlineData(AggregateType.Count, "10")]
	[InlineData(AggregateType.Sum, "255")]
	[InlineData(AggregateType.Min, "21")]
	[InlineData(AggregateType.Max, "30")]
	public void The_footer_totals_the_rows_on_the_page(AggregateType aggregate, string expected) {
		var grid = this.Render<DataGrid<Person>>(p => p
			.Add(g => g.Data, Many)
			.Add(g => g.ItemKey, (Func<Person, object>)(x => x.Id))
			.Add(g => g.ShowFooter, true)
			.AddChildContent<DataGridColumn<Person>>(c => c.Add(x => x.Field, "Name"))
			.AddChildContent<DataGridColumn<Person>>(c => c
				.Add(x => x.Field, "Age")
				.Add(x => x.Aggregate, aggregate)));

		grid.FindAll("tfoot td")[1].TextContent.Trim().Should().Be(expected);
	}

	[Fact]
	public void New_data_replaces_the_rows_and_the_count() {
		var grid = this.RenderPaged(Many);

		grid.Render(p => p.Add(g => g.Data, Many.Take(3).ToList()));

		RowNames(grid).Should().Equal(Expected(1, 3));
		PageSummary(grid).Should().Be("Showing1-3of3items");
	}

	[Fact]
	public void New_data_with_enough_rows_stays_on_the_same_page() {
		var grid = this.RenderPaged(Many);
		grid.Find("li.next button").Click();

		grid.Render(p => p.Add(g => g.Data, Many.ToList()));

		grid.Instance.Page.Should().Be(2);
		RowNames(grid).Should().Equal(Expected(11, 20));
	}

	[Fact]
	public void New_data_with_fewer_pages_goes_back_to_the_first_page() {
		var grid = this.RenderPaged(Many);
		grid.Find("li[title='Page 3'] button").Click();

		grid.Render(p => p.Add(g => g.Data, Many.Take(12).ToList()));

		grid.Instance.Page.Should().Be(1);
		RowNames(grid).Should().Equal(Expected(1, 10));
	}

	[Theory]
	[InlineData("en-GB")]
	[InlineData("de-DE")]
	[InlineData("fr-FR")]
	[InlineData("es-MX")]
	public void The_grid_renders_under_any_culture(string culture) {
		using var _ = new CultureScope(culture, culture);

		var grid = this.RenderPaged(Many);

		RowNames(grid).Should().Equal(Expected(1, 10));
	}

	[Fact]
	public void A_formatted_cell_uses_the_culture_of_the_footer() {
		using var _ = new CultureScope("de-DE", "en-US");

		var grid = this.Render<DataGrid<Person>>(p => p
			.Add(g => g.Data, Many)
			.Add(g => g.ItemKey, (Func<Person, object>)(x => x.Id))
			.Add(g => g.ShowFooter, true)
			.AddChildContent<DataGridColumn<Person>>(c => c.Add(x => x.Field, "Name"))
			.AddChildContent<DataGridColumn<Person>>(c => c
				.Add(x => x.Field, "Age")
				.Add(x => x.Format, "N1")
				.Add(x => x.Aggregate, AggregateType.Min)));

		grid.FindAll("tbody tr")[0].QuerySelectorAll("td")[1].TextContent.Trim().Should().Be("21,0");
		grid.FindAll("tfoot td")[1].TextContent.Trim().Should().Be("21,0");
	}

	[Fact]
	public async Task Null_data_empties_the_grid_and_its_paging() {
		var grid = this.RenderPaged(Many);
		grid.Find("li.next button").Click();

		grid.Render(p => p.Add(g => g.Data, null));
		await grid.InvokeAsync(grid.Instance.NextPage);

		RowNames(grid).Should().BeEmpty();
		grid.Find("tbody").TextContent.Trim().Should().Be("No records to display");
		grid.FindAll(".datagrid-footer").Should().BeEmpty();
		grid.Instance.TotalPages.Should().Be(0);
	}

	[Fact]
	public void Data_that_comes_back_after_null_starts_at_the_first_page() {
		var grid = this.RenderPaged(Many);
		grid.Find("li.next button").Click();

		grid.Render(p => p.Add(g => g.Data, null));
		grid.Render(p => p.Add(g => g.Data, Many.ToList()));

		RowNames(grid).Should().Equal(Expected(1, 10));
		PageSummary(grid).Should().Be("Showing1-10of25items");
	}

	private IRenderedComponent<PeopleGrid> RenderGrid() =>
		this.Render<PeopleGrid>(p => p.Add(g => g.Data, People));

	private IRenderedComponent<DataGrid<Person>> RenderPaged(
		List<Person> data,
		Action<ComponentParameterCollectionBuilder<DataGrid<Person>>>? configure = null) =>
		this.Render<DataGrid<Person>>(p => {
			p.Add(g => g.Data, data)
				.Add(g => g.ItemKey, (Func<Person, object>)(x => x.Id))
				.AddChildContent<DataGridColumn<Person>>(c => c.Add(x => x.Field, "Name"))
				.AddChildContent<DataGridColumn<Person>>(c => c.Add(x => x.Field, "Age"))
				.AddChildContent<DataGridColumn<Person>>(c => c.Add(x => x.Field, "City"));
			configure?.Invoke(p);
		});

	private IRenderedComponent<DataGrid<Person>> RenderDefaultSorted(bool descending) =>
		this.Render<DataGrid<Person>>(p => p
			.Add(g => g.Data, Many)
			.Add(g => g.ItemKey, (Func<Person, object>)(x => x.Id))
			.AddChildContent<DataGridColumn<Person>>(c => c.Add(x => x.Field, "Name"))
			.AddChildContent<DataGridColumn<Person>>(c => c
				.Add(x => x.Field, "Age")
				.Add(x => x.DefaultSortColumn, true)
				.Add(x => x.DefaultSortDescending, descending)
				.Add(x => x.ChildContent, (Person person) => $"<b>{person.Age}</b>")));

	private static List<string> Names(IRenderedComponent<PeopleGrid> grid) =>
		[.. grid.FindAll("tbody tr")
			.Select(row => People.Single(p => row.TextContent.Contains(p.Name)).Name)];

	private static List<string> RowNames(IRenderedComponent<DataGrid<Person>> grid) =>
		[.. grid.FindAll("tbody tr[aria-rowindex]").Select(row => row.QuerySelector("td")!.TextContent.Trim())];

	private static IEnumerable<string> Expected(int first, int last) =>
		Enumerable.Range(first, last - first + 1).Select(i => $"P{i:00}");

	private static string PageSummary(IRenderedComponent<DataGrid<Person>> grid) =>
		Whitespace().Replace(grid.Find(".datagrid-footer-items-container > div:nth-child(2)").TextContent, "");

	private static void Search(IRenderedComponent<DataGrid<Person>> grid, string text) {
		grid.Find(".datagrid-search input").Input(text);
		grid.Find(".datagrid-search input").KeyPress(new KeyboardEventArgs { Key = "Enter" });
	}

	private static void ClickRow(IRenderedComponent<DataGrid<Person>> grid, int index, bool ctrl = false, bool shift = false) =>
		grid.FindAll("tbody tr[aria-rowindex]")[index].Click(new MouseEventArgs { Detail = 1, CtrlKey = ctrl, ShiftKey = shift });

	[GeneratedRegex(@"\s+")]
	private static partial Regex Whitespace();

}
