namespace Cirreum.Components;

using Cirreum.Components.Interop;
using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;

/// <summary>
/// Loads the script module of a component.
/// </summary>
/// <remarks>
/// A script is a network request, so it can fail when nothing is wrong with the component. It is tried twice and then
/// logged. The component goes on without it and keeps showing its content.
/// </remarks>
internal static class ScriptLoader {

	private static readonly TimeSpan RetryDelay = TimeSpan.FromMilliseconds(500);

	extension(IJSRuntime js) {

		/// <summary>
		/// Loads a script module.
		/// </summary>
		/// <param name="path">The path of the module.</param>
		/// <param name="logger">Receives the error when the module cannot be loaded.</param>
		/// <param name="cancellationToken">Canceled when the component is disposed.</param>
		/// <returns>The module, or <see langword="null"/> when it could not be loaded or the component is gone.</returns>
		public Task<IJSInProcessObjectReference?> LoadScriptAsync(string path, ILogger logger, CancellationToken cancellationToken = default) =>
			LoadAsync(p => js.InvokeAsync<IJSInProcessObjectReference>("import", p), path, logger, cancellationToken);

	}

	extension(IJSAppModule js) {

		/// <inheritdoc cref="extension(IJSRuntime).LoadScriptAsync(string, ILogger, CancellationToken)"/>
		public Task<IJSInProcessObjectReference?> LoadScriptAsync(string path, ILogger logger, CancellationToken cancellationToken = default) =>
			LoadAsync(p => js.InvokeAsync<IJSInProcessObjectReference>("import", p), path, logger, cancellationToken);

	}

	private static async Task<IJSInProcessObjectReference?> LoadAsync(
		Func<string, ValueTask<IJSInProcessObjectReference>> import,
		string path,
		ILogger logger,
		CancellationToken cancellationToken) {

		IJSInProcessObjectReference module;

		try {
			try {
				module = await import(path);
			} catch (JSException) {
				await Task.Delay(RetryDelay, cancellationToken);
				// A browser may remember that a module failed, so the second request has an address of its own.
				module = await import($"{path}?retry");
			}
		} catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) {
			return null;
		} catch (JSException ex) {
			logger.LogError(ex, "The script {Path} could not be loaded. The component works without its script features.", path);
			return null;
		}

		// The component can be disposed while the script loads. Nothing would dispose the module then.
		if (cancellationToken.IsCancellationRequested) {
			module.Dispose();
			return null;
		}

		return module;

	}

}
