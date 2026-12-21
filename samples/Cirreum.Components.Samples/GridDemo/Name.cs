namespace Cirreum.Components.Samples.GridDemo;

/// <summary>
/// A person's name: a nested field the grid can show, sort and filter.
/// </summary>
public sealed class Name {

	public string First { get; set; } = "";
	public string Last { get; set; } = "";

	public override string ToString() => $"{this.First} {this.Last}";

}
