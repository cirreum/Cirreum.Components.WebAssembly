namespace Cirreum.Components.Tests;

using System.Reflection;

/// <summary>
/// An interop service on a server: every call fails, because there is no browser.
/// </summary>
public class NoBrowser : DispatchProxy {

	protected override object? Invoke(MethodInfo? targetMethod, object?[]? args) =>
		throw new InvalidOperationException($"There is no browser to call {targetMethod?.Name} in.");

}
