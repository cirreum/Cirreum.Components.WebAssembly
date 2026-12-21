namespace Cirreum.Components.Tests;

/// <summary>
/// A row with a column of each type that a filter has to handle.
/// </summary>
public sealed record Thing(
	int Id,
	Shade? Shade,
	Guid Code,
	DateOnly Day,
	TimeOnly At,
	TimeSpan Length,
	char Letter,
	double Weight,
	int Count);

public enum Shade {
	Red,
	Green
}
