namespace Cirreum.Components.Authentication;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.WebAssembly.Authentication;

/// <summary>
/// A Blazor component that extends <see cref="RemoteAuthenticatorViewCore{RemoteAuthenticationState}"/>
/// to automatically integrate authenticated user context with telemetry systems.
/// Captures user identity on successful login and clears context on logout.
/// </summary>
/// <remarks>
/// <para>
/// This component works with any telemetry provider that implements <see cref="ITelemetryUserContext"/>.
/// Register your telemetry integration (e.g., Application Insights, OpenTelemetry) to have the
/// authenticated user context automatically established upon successful login and cleared on logout.
/// </para>
/// <para>
/// The component extracts the user's name claim and optional tenant identifier from the authentication
/// state and propagates them to the telemetry system for correlation with application events.
/// </para>
/// </remarks>
public class ClientAuthenticationView : RemoteAuthenticatorViewCore<RemoteAuthenticationState> {
	private readonly EventCallback<RemoteAuthenticationState> _logInSucceeded;
	private readonly EventCallback<RemoteAuthenticationState> _logOutSucceeded;
	private EventCallback<RemoteAuthenticationState> _applicationLogInSucceeded;
	private EventCallback<RemoteAuthenticationState> _applicationLogOutSucceeded;

	public ClientAuthenticationView() {
		this.AuthenticationState = new RemoteAuthenticationState();
		this._logInSucceeded = EventCallback.Factory.Create<RemoteAuthenticationState>(this, this.LoginSucceeded);
		this._logOutSucceeded = EventCallback.Factory.Create<RemoteAuthenticationState>(this, this.LogoutSucceeded);
	}

	[Inject]
	private ITelemetryUserContext? UserTelemetryContext { get; set; }

	[CascadingParameter]
	private Task<AuthenticationState>? AuthState { get; set; }

	// The application's own callbacks run after the telemetry is set or cleared.
	protected override Task OnParametersSetAsync() {
		if (!this.OnLogInSucceeded.Equals(this._logInSucceeded)) {
			this._applicationLogInSucceeded = this.OnLogInSucceeded;
			this.OnLogInSucceeded = this._logInSucceeded;
		}
		if (!this.OnLogOutSucceeded.Equals(this._logOutSucceeded)) {
			this._applicationLogOutSucceeded = this.OnLogOutSucceeded;
			this.OnLogOutSucceeded = this._logOutSucceeded;
		}
		return base.OnParametersSetAsync();
	}

	private async Task LoginSucceeded(RemoteAuthenticationState clientAuthState) {

		if (this.AuthState is not null &&
			this.UserTelemetryContext?.IsEnabled == true) {
			// get the newly authenticated user
			var authState = await this.AuthState;

			// User Name
			var authUserId = AuthUtil.CleanString(
				authState.User.FindFirst("name")?.Value,
				"guest");

			// optional Account Id
			var accountId = AuthUtil.CleanString(
				AuthUtil.TryGetTenantId(authState.User),
				string.Empty);

			// set authenticated user context for telemetry
			await this.UserTelemetryContext.SetAuthenticatedUser(
				authUserId,
				accountId,
				storeInCookie: true);
		}

		await this._applicationLogInSucceeded.InvokeAsync(clientAuthState);
	}

	private async Task LogoutSucceeded(RemoteAuthenticationState clientAuthState) {
		if (this.UserTelemetryContext?.IsEnabled == true) {
			await this.UserTelemetryContext.ClearAuthenticatedUser();
		}

		await this._applicationLogOutSucceeded.InvokeAsync(clientAuthState);
	}
}