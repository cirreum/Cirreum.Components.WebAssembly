namespace Cirreum.Components.Tests;

using Microsoft.AspNetCore.Components;

public sealed class ServerNavigationManager : NavigationManager {

	public ServerNavigationManager() => this.Initialize("https://example.test/", "https://example.test/");

	public string? NavigatedTo { get; private set; }

	protected override void NavigateToCore(string uri, NavigationOptions options) => this.NavigatedTo = uri;

}
