namespace Cirreum.Components.Tests;

using Cirreum.Components.Interop;
using Cirreum.Extensions;
using Cirreum.Storage;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;

/// <summary>
/// Renders components as if interactive, with the browser replaced by substitutes.
/// </summary>
public abstract class ComponentTestContext : BunitContext {

	protected ComponentTestContext() {
		// Blazor's own calls, such as focusing an element.
		this.JSInterop.Mode = JSRuntimeMode.Loose;

		this.JSApp
			.InvokeAsync<IJSInProcessObjectReference>(default!, default(object?[]))
			.ReturnsForAnyArgs(_ => new ValueTask<IJSInProcessObjectReference>(this.Module));

		this.Services.AddCoreComponents();
		this.Services.AddSingleton(this.JSApp);
		this.Services.AddSingleton(this.ClickDetector);
		this.Services.AddSingleton(Substitute.For<ISessionStorageService>());
	}

	/// <summary>The application-wide interop.</summary>
	protected IJSAppModule JSApp { get; } = Substitute.For<IJSAppModule>();

	/// <summary>Reports clicks inside and outside an element.</summary>
	protected IClickDetectorService ClickDetector { get; } = Substitute.For<IClickDetectorService>();

	/// <summary>The script module that every component receives from its import.</summary>
	protected IJSInProcessObjectReference Module { get; } = Substitute.For<IJSInProcessObjectReference>();

	/// <summary>The names of the script functions that components called, in order.</summary>
	protected IEnumerable<string?> ModuleCalls =>
		this.Module.ReceivedCalls().Select(c => c.GetArguments().FirstOrDefault() as string);

}
