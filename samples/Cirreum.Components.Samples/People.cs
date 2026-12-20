namespace Cirreum.Components.Samples;

/// <summary>
/// The same people every time, so that the server and the browser render the same rows.
/// </summary>
public static class People {

	private static readonly string[] Names = ["Ann", "Ben", "Cleo", "Dan", "Eve", "Finn", "Gwen", "Hugo"];
	private static readonly string?[] Cities = ["Austin", "Boise", null, "Denver", "El Paso"];

	public static List<Person> Create(int count) => [
		.. Enumerable.Range(1, count).Select(i => new Person(
			i,
			$"{Names[i % Names.Length]} {i}",
			20 + (i * 7 % 50),
			Cities[i % Cities.Length],
			new DateOnly(2020, 1, 1).AddDays(i * 37)))
	];

}
