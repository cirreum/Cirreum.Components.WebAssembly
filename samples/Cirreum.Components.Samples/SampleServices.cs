namespace Cirreum.Components.Samples;

using Cirreum.Components.Interop;
using Cirreum.Extensions;
using Cirreum.Startup;
using Cirreum.Storage;
using Microsoft.Extensions.DependencyInjection;

public static class SampleServices {

	extension(IServiceCollection services) {

		/// <summary>
		/// Adds what the components need, in the browser as well as on the server.
		/// </summary>
		public IServiceCollection AddSampleServices() => services
			.AddCoreComponents()
			.AddScoped<IJSAppModule, JSAppModule>()
			.AddScoped<ClickDetectorService>()
			.AddScoped<IClickDetectorService>(sp => sp.GetRequiredService<ClickDetectorService>())
			.AddScoped<IAutoInitialize>(sp => sp.GetRequiredService<ClickDetectorService>())
			.AddScoped<ISessionStorageService, SampleSessionStorage>();

	}

	extension(IServiceProvider services) {

		/// <summary>
		/// Loads the scripts that have to be there before the first component renders. Only for the browser.
		/// </summary>
		public async Task LoadScriptsAsync() {
			await services.GetRequiredService<IJSAppModule>().InitializeAsync();
			foreach (var service in services.GetServices<IAutoInitialize>()) {
				await service.InitializeAsync();
			}
		}

	}

}
