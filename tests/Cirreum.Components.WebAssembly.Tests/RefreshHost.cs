namespace Cirreum.Components.Tests;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

/// <summary>
/// A page that reloads its grid's data from the refresh button, the way an application does.
/// </summary>
public sealed class RefreshHost : ComponentBase {

	public List<Person> People { get; private set; } = [new(1, "Ben", 30), new(2, "Ann", 20)];

	public List<bool> Refreshing { get; } = [];

	public DataGrid<Person>? Grid { get; private set; }

	protected override void BuildRenderTree(RenderTreeBuilder builder) {
		builder.OpenComponent<DataGrid<Person>>(0);
		builder.AddAttribute(1, nameof(DataGrid<Person>.Data), this.People);
		builder.AddAttribute(2, nameof(DataGrid<Person>.OnRefreshData), EventCallback.Factory.Create(this, this.ReloadAsync));
		builder.AddAttribute(3, nameof(DataGrid<Person>.IsRefreshingChanged), EventCallback.Factory.Create<bool>(this, this.Refreshing.Add));
		builder.AddAttribute(4, nameof(DataGrid<Person>.ChildContent), (RenderFragment)(content => {
			content.OpenComponent<DataGridColumn<Person>>(0);
			content.AddAttribute(1, nameof(DataGridColumn<Person>.Field), "Name");
			content.CloseComponent();
		}));
		builder.AddComponentReferenceCapture(5, grid => this.Grid = (DataGrid<Person>)grid);
		builder.CloseComponent();
	}

	private async Task ReloadAsync() {
		await Task.Yield();
		this.People = [new(3, "Cat", 40), new(4, "Dan", 50), new(5, "Eve", 60)];
	}

}
