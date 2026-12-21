namespace Cirreum.Components.Tests;

/// <summary>
/// A row with a value of each numeric type, for the footer totals.
/// </summary>
public sealed record Reading(
	int Id,
	int Int,
	long Long,
	int? NullableInt,
	short Short,
	ulong ULong,
	float Float,
	double Double,
	decimal Decimal,
	Place Place);

public sealed record Place(int Floor);
