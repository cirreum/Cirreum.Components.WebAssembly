namespace Cirreum.Components.Tests;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;

/// <summary>
/// A component's script is a network request. The component has to cope when it fails.
/// </summary>
public sealed class ScriptLoadingTests : ComponentTestContext {

	private readonly RecordingLoggerProvider _log = new();
	private readonly List<string> _requests = [];

	public ScriptLoadingTests() {
		this.Services.AddLogging(b => b.AddProvider(this._log));
		this.Module.Invoke<int[]>(default!, default).ReturnsForAnyArgs([0, 1]);
	}

	[Fact]
	public void A_script_that_fails_once_is_requested_again_at_another_address() {
		this.FailRequests(1);

		this.Render<TwoTabs>();

		this.WaitFor(() => this.Module.ReceivedCalls().Any());
		this._requests.Should().HaveCountGreaterThanOrEqualTo(2);
		this._requests.Should().OnlyHaveUniqueItems();
		this._log.Errors.Should().BeEmpty();
	}

	[Fact]
	public void Tabs_without_their_script_show_every_tab_and_switch() {
		this.FailRequests(int.MaxValue);
		var tabs = this.Render<TwoTabs>();
		this.WaitFor(() => this._log.Errors.Any(e => e.Contains("Tabs.razor.js")));
		tabs.WaitForElements("[role=tab]", 2);

		tabs.FindAll("[role=tab]")[1].Click();

		tabs.FindAll(".overflowed").Should().BeEmpty();
		tabs.FindAll("[role=tab]")[1].GetAttribute("aria-selected").Should().Be("true");
	}

	[Fact]
	public void A_dropdown_without_its_script_opens() {
		this.FailRequests(int.MaxValue);
		var dropdown = this.Render<OneDropdown>();
		this.WaitFor(() => !this._log.Errors.IsEmpty);

		dropdown.Find("button").Click();

		dropdown.WaitForAssertion(() => dropdown.Find(".dropdown-menu").ClassList.Should().Contain("show"));
	}

	[Fact]
	public void A_grid_without_its_script_shows_and_sorts_its_rows() {
		this.FailRequests(int.MaxValue);
		var grid = this.Render<DataGrid<Person>>(p => p
			.Add(g => g.Data, [new(1, "Ben", 30), new(2, "Ann", 20)])
			.AddChildContent<DataGridColumn<Person>>(c => c.Add(x => x.Field, "Name")));
		this.WaitFor(() => this._log.Errors.Any(e => e.Contains("DataGrid.razor.js")));

		grid.Find("th .sortable").Click();

		grid.FindAll("tbody tr[aria-rowindex] td").Select(td => td.TextContent.Trim()).Should().Equal("Ann", "Ben");
	}

	[Fact]
	public async Task A_script_that_arrives_after_its_component_is_gone_is_disposed() {
		var script = new TaskCompletionSource<IJSInProcessObjectReference>();
		this.JSApp
			.InvokeAsync<IJSInProcessObjectReference>(default!, default(object?[]))
			.ReturnsForAnyArgs(_ => new ValueTask<IJSInProcessObjectReference>(script.Task));
		this.Render<OneDropdown>();

		await this.DisposeComponentsAsync();
		script.SetResult(this.Module);

		this.WaitFor(() => this.Module.ReceivedCalls().Any());
		this.Module.ReceivedCalls().Select(c => c.GetMethodInfo().Name).Should().Equal(nameof(IDisposable.Dispose));
	}

	[Fact]
	public async Task The_click_detector_without_its_script_ignores_registrations() {
		var js = Substitute.For<IJSRuntime>();
		js.InvokeAsync<IJSInProcessObjectReference>(default!, default)
			.ReturnsForAnyArgs(_ => ValueTask.FromException<IJSInProcessObjectReference>(new JSException("offline")));
		using var logging = new LoggerFactory([this._log]);
		using var service = new ClickDetectorService(js, logging.CreateLogger<ClickDetectorService>());
		await service.InitializeAsync();

		var register = () => service.Register("id", _ => Task.CompletedTask);

		register.Should().NotThrow();
		this._log.Errors.Should().ContainSingle();
	}

	private void FailRequests(int count) =>
		this.JSApp
			.InvokeAsync<IJSInProcessObjectReference>(default!, default(object?[]))
			.ReturnsForAnyArgs(call => {
				this._requests.Add((string)call.Arg<object?[]>()[0]!);
				return count-- > 0
					? ValueTask.FromException<IJSInProcessObjectReference>(new JSException("offline"))
					: new ValueTask<IJSInProcessObjectReference>(this.Module);
			});

	private void WaitFor(Func<bool> condition) =>
		SpinWait.SpinUntil(condition, TimeSpan.FromSeconds(5)).Should().BeTrue();

}
