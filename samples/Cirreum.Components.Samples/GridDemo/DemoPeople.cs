namespace Cirreum.Components.Samples.GridDemo;

/// <summary>
/// Made-up customers. The same ones every time, so that the server and the browser render the same rows.
/// </summary>
public static class DemoPeople {

	private static readonly string[] First = ["Trujillo", "Mara", "Desmond", "Ines", "Kofi", "Lena", "Otis", "Priya", "Rafael", "Sigrid"];
	private static readonly string[] Last = ["Cooley", "Vance", "Okafor", "Lindqvist", "Moreau", "Haddad", "Brennan", "Sato", "Quintero", "Abbott"];
	private static readonly string[] Companies = ["Vicon", "Zentrix", "Orbiflex", "Quarex", "Nimbus"];
	private static readonly string[] Sentences = [
		"Prefers email over phone calls.",
		"Asked about the annual plan.",
		"Moved to a new office last spring.",
		"Wants invoices in the first week.",
		"Referred two other customers.",
		"Has a question about the last statement."
	];

	public static PersonData[] Create(int count) => [
		.. Enumerable.Range(1, count).Select(i => {
			var first = First[i % First.Length];
			var last = Last[i * 3 % Last.Length];
			var company = Companies[i % Companies.Length];
			return new PersonData {
				Id = i,
				Name = new() { First = first, Last = last },
				FullName = $"{first} {last}",
				Company = company,
				Email = $"{first}.{last}@{company}.example".ToLowerInvariant(),
				Paid = (i % 3) switch { 0 => null, 1 => true, _ => false },
				Balance = Math.Round(i * 997.31m % 12000m, 2),
				CreditCardType = (CreditCard)(i % 3),
				Registered = new DateTime(2014, 1, 3, 8, 7, 49, DateTimeKind.Utc).AddDays(i * 41),
				ActiveDataOffset = i % 4 == 0 ? null : new DateTimeOffset(2018, 6, 27, 7, 8, 42, TimeSpan.Zero).AddHours(i * 53),
				Summary = Sentences[i % Sentences.Length]
			};
		})
	];

}
