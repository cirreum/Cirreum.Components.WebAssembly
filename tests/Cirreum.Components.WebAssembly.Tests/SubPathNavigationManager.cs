namespace Cirreum.Components.Tests;

using Microsoft.AspNetCore.Components;

/// <summary>
/// An application hosted under /app/, which records where it was sent.
/// </summary>
public sealed class SubPathNavigationManager : NavigationManager {

	public SubPathNavigationManager() => this.Initialize("https://example.test/app/", "https://example.test/app/orders");

	public List<string> Visited { get; } = [];

	protected override void NavigateToCore(string uri, NavigationOptions options) =>
		this.Visited.Add(this.ToAbsoluteUri(uri).ToString());

}
