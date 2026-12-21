namespace Cirreum.Components.Tests;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

/// <summary>
/// A grid whose Age and City columns can be added, removed, shown and hidden after the first render.
/// </summary>
public sealed class ColumnsHost : ComponentBase {

	public static readonly List<Person> People = [
		new(1, "Ben", 30, "Oslo"),
		new(2, "Ann", 20, "Rome"),
		new(3, "Cat", 40, "Oslo"),
	];

	[Parameter] public bool WithAge { get; set; } = true;
	[Parameter] public bool AgeVisible { get; set; } = true;
	[Parameter] public bool WithCity { get; set; } = true;
	[Parameter] public bool CityVisible { get; set; } = true;

	protected override void BuildRenderTree(RenderTreeBuilder builder) {
		builder.OpenComponent<DataGrid<Person>>(0);
		builder.AddAttribute(1, nameof(DataGrid<Person>.Data), People);
		builder.AddAttribute(2, nameof(DataGrid<Person>.ItemKey), (Func<Person, object>)(p => p.Id));
		builder.AddAttribute(3, nameof(DataGrid<Person>.ChildContent), (RenderFragment)(content => {
			Column(content, 10, "Name", true);
			if (this.WithAge) {
				Column(content, 20, "Age", this.AgeVisible);
			}
			if (this.WithCity) {
				Column(content, 30, "City", this.CityVisible);
			}
		}));
		builder.CloseComponent();
	}

	private static void Column(RenderTreeBuilder builder, int sequence, string field, bool visible) {
		builder.OpenComponent<DataGridColumn<Person>>(sequence);
		builder.AddAttribute(sequence + 1, nameof(DataGridColumn<Person>.Field), field);
		builder.AddAttribute(sequence + 2, nameof(DataGridColumn<Person>.Visible), visible);
		builder.CloseComponent();
	}

}
