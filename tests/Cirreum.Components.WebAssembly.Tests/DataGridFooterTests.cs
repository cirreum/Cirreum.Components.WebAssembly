namespace Cirreum.Components.Tests;

/// <summary>
/// The footer adds up, averages and finds the smallest and largest value of every numeric type.
/// </summary>
public sealed class DataGridFooterTests : ComponentTestContext {

	private static readonly List<Reading> Readings = [
		new(1, 1, 1, 1, 1, 1, 1, 1, 1, new(1)),
		new(2, 2, 2, null, 2, 2, 2, 2, 2, new(2)),
		new(3, 3, 3, 3, 3, 3, 3, 3, 3, new(3)),
	];

	[Theory]
	[InlineData("Int", "6", "2")]
	[InlineData("Long", "6", "2")]
	[InlineData("NullableInt", "4", "2")]
	[InlineData("Short", "6", "2")]
	[InlineData("ULong", "6", "2")]
	[InlineData("Float", "6", "2")]
	[InlineData("Double", "6", "2")]
	[InlineData("Decimal", "6", "2")]
	[InlineData("Place.Floor", "6", "2")]
	public void Sum_and_Average_work_for_every_numeric_type(string field, string sum, string average) {
		using var _ = new CultureScope("en-US", "en-US");

		this.Footer(field, AggregateType.Sum).Should().Be(sum);
		this.Footer(field, AggregateType.Average).Should().Be(average);
	}

	[Theory]
	[InlineData("Int")]
	[InlineData("Place.Floor")]
	public void Min_and_Max_work_for_a_field_and_a_nested_field(string field) {
		using var _ = new CultureScope("en-US", "en-US");

		this.Footer(field, AggregateType.Min).Should().Be("1");
		this.Footer(field, AggregateType.Max).Should().Be("3");
	}

	[Fact]
	public void An_average_that_is_not_whole_keeps_its_fraction() {
		using var _ = new CultureScope("en-US", "en-US");

		this.Footer("Int", AggregateType.Average, "N2", [.. Readings, Readings[0] with { Id = 4 }]).Should().Be("1.75");
	}

	[Fact]
	public void A_number_filter_on_a_nested_field_starts_at_its_smallest_value() {
		var grid = this.Render<DataGrid<Reading>>(p => p
			.Add(g => g.Data, Readings)
			.Add(g => g.ItemKey, (Func<Reading, object>)(x => x.Id))
			.AddChildContent<DataGridColumn<Reading>>(c => c.Add(x => x.Field, "Place.Floor")));

		grid.Find(".filterable").Click();

		grid.Find("input[type=number]").GetAttribute("value").Should().Be("1");
	}

	private string Footer(string field, AggregateType aggregate, string format = "", List<Reading>? data = null) {
		var grid = this.Render<DataGrid<Reading>>(p => p
			.Add(g => g.Data, data ?? Readings)
			.Add(g => g.ItemKey, (Func<Reading, object>)(x => x.Id))
			.Add(g => g.ShowFooter, true)
			.AddChildContent<DataGridColumn<Reading>>(c => c
				.Add(x => x.Field, field)
				.Add(x => x.Format, format)
				.Add(x => x.Aggregate, aggregate)));

		return grid.Find("tfoot td").TextContent.Trim();
	}

}
