namespace Cirreum.Components.Samples.GridDemo;

using System.ComponentModel;

public enum CreditCard {
	none = 0,
	[Description("Master Card")]
	MasterCard = 1,
	Visa = 2
}
