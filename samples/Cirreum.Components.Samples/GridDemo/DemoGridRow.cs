namespace Cirreum.Components.Samples.GridDemo;

/// <summary>
/// A row of the grid controls demo: something to edit in a cell and in the row's details.
/// </summary>
public sealed class DemoGridRow {

	public required int Id { get; init; }

	public required string Name { get; init; }

	public bool Done { get; set; }

	public string Notes { get; set; } = "";

	public string Category { get; set; } = "Normal";

	public string Comments { get; set; } = "";

}
