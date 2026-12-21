namespace Cirreum.Components.Samples.GridDemo;

/// <summary>
/// A customer of the DataGrid demo pages.
/// </summary>
public sealed class PersonData {

	public int Id { get; set; }
	public Name Name { get; set; } = new();
	public string FullName { get; set; } = "";
	public string Company { get; set; } = "";
	public string Email { get; set; } = "";
	public bool? Paid { get; set; }
	public decimal Balance { get; set; }
	public CreditCard CreditCardType { get; set; }
	public DateTime Registered { get; set; }
	public DateTimeOffset? ActiveDataOffset { get; set; }
	public string Summary { get; set; } = "";

}
