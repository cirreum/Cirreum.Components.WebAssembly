namespace Cirreum.Components.Tests;

using System.Text.Json;
using Bunit.TestDoubles;
using Cirreum.Components.Authentication;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.WebAssembly.Authentication;
using Microsoft.Extensions.DependencyInjection;

/// <summary>
/// The login hints reach either provider, the application's own callbacks still run, and an application under a sub-path
/// stays in it.
/// </summary>
public sealed class AuthenticationTests : ComponentTestContext {

	[Fact]
	public void The_login_button_sends_the_hints_by_the_names_of_both_providers() {
		var button = this.Render<LoginButton>(p => p
			.Add(b => b.LoginHint, "pat@example.test")
			.Add(b => b.DomainHint, "example.test")
			.Add(b => b.LoginPrompt, OidcPrompt.SelectAccount));

		button.Find("button").Click();

		AssertHints(this.LoginParameters());
	}

	[Fact]
	public void RedirectToLogin_sends_the_hints_by_the_names_of_both_providers() {
		this.Render<RedirectToLogin>(p => p
			.Add(r => r.LoginHint, "pat@example.test")
			.Add(r => r.DomainHint, "example.test")
			.Add(r => r.LoginPrompt, OidcPrompt.SelectAccount));

		AssertHints(this.LoginParameters());
	}

	[Fact]
	public void RedirectToUnauthorized_stays_under_the_sub_path() {
		var navigation = new SubPathNavigationManager();
		this.Services.AddSingleton<NavigationManager>(navigation);

		this.Render<RedirectToUnauthorized>(p => p.Add(r => r.IncludeReturnUrl, true));

		navigation.Visited.Should().ContainSingle()
			.Which.Should().StartWith("https://example.test/app/unauthorized?returnUrl=");
	}

	[Fact]
	public void RedirectToUnauthorized_keeps_a_full_address() {
		var navigation = new SubPathNavigationManager();
		this.Services.AddSingleton<NavigationManager>(navigation);

		this.Render<RedirectToUnauthorized>(p => p.Add(r => r.UnauthorizedPage, "https://other.test/denied"));

		navigation.Visited.Should().Equal("https://other.test/denied");
	}

	[Fact]
	public async Task The_applications_login_and_logout_callbacks_still_run() {
		List<string> called = [];
		var service = Substitute.For<IRemoteAuthenticationService<RemoteAuthenticationState>>();
		service.CompleteSignInAsync(default!).ReturnsForAnyArgs(new RemoteAuthenticationResult<RemoteAuthenticationState> {
			Status = RemoteAuthenticationStatus.Success,
			State = new RemoteAuthenticationState()
		});
		service.CompleteSignOutAsync(default!).ReturnsForAnyArgs(new RemoteAuthenticationResult<RemoteAuthenticationState> {
			Status = RemoteAuthenticationStatus.Success,
			State = new RemoteAuthenticationState()
		});
		this.Services.AddOidcAuthentication(o => o.ProviderOptions.Authority = "https://example.test");
		this.Services.AddSingleton(service);
		this.Services.AddSingleton(Substitute.For<ITelemetryUserContext>());

		this.Render<ClientAuthenticationView>(p => p
			.Add(v => v.Action, RemoteAuthenticationActions.LogInCallback)
			.Add(v => v.ApplicationPaths, new RemoteAuthenticationApplicationPathsOptions())
			.Add(v => v.OnLogInSucceeded, (RemoteAuthenticationState _) => called.Add("login")));
		this.Render<ClientAuthenticationView>(p => p
			.Add(v => v.Action, RemoteAuthenticationActions.LogOutCallback)
			.Add(v => v.ApplicationPaths, new RemoteAuthenticationApplicationPathsOptions())
			.Add(v => v.OnLogOutSucceeded, (RemoteAuthenticationState _) => called.Add("logout")));
		await Task.Delay(100);

		called.Should().Equal("login", "logout");
	}

	private JsonElement LoginParameters() {
		var navigation = this.Services.GetRequiredService<BunitNavigationManager>();
		var state = navigation.History.First().Options.HistoryEntryState;
		state.Should().NotBeNull();
		using var document = JsonDocument.Parse(state!);
		return document.RootElement.GetProperty("additionalRequestParameters").Clone();
	}

	private static void AssertHints(JsonElement parameters) {
		var text = parameters.ToString();
		parameters.GetProperty("loginHint").GetString().Should().Be("pat@example.test", text);
		parameters.GetProperty("login_hint").GetString().Should().Be("pat@example.test", text);
		parameters.GetProperty("domainHint").GetString().Should().Be("example.test", text);
		parameters.GetProperty("extraQueryParams").GetProperty("domain_hint").GetString().Should().Be("example.test", text);
		parameters.GetProperty("prompt").GetString().Should().Be("select_account", text);
	}

}
