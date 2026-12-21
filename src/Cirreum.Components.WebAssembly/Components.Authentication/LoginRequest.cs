namespace Cirreum.Components.Authentication;

using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Components.WebAssembly.Authentication;

/// <summary>
/// Builds the sign-in request of <see cref="LoginButton"/> and <see cref="RedirectToLogin"/>.
/// </summary>
/// <remarks>
/// Each provider's script spreads the extra parameters into its own sign-in request, under its own names: MSAL reads
/// <c>loginHint</c> and <c>domainHint</c>, and the OIDC client reads <c>login_hint</c>, with <c>domain_hint</c> among its
/// extra query parameters. Each ignores the names it does not know, so both are sent.
/// </remarks>
internal static class LoginRequest {

	public static InteractiveRequestOptions Create(string returnUrl, string? loginHint, string? domainHint, OidcPrompt? prompt) {
		InteractiveRequestOptions requestOptions = new() {
			Interaction = InteractionType.SignIn,
			ReturnUrl = returnUrl
		};
		if (!string.IsNullOrWhiteSpace(loginHint)) {
			requestOptions.TryAddAdditionalParameter("loginHint", loginHint);
			requestOptions.TryAddAdditionalParameter("login_hint", loginHint);
		}
		if (!string.IsNullOrWhiteSpace(domainHint)) {
			requestOptions.TryAddAdditionalParameter("domainHint", domainHint);
			// The package's own serializer knows JsonElement, not dictionaries.
			var extraQueryParams = JsonSerializer.SerializeToElement(new Dictionary<string, string> { ["domain_hint"] = domainHint }, LoginRequestJsonContext.Default.DictionaryStringString);
			requestOptions.TryAddAdditionalParameter("extraQueryParams", extraQueryParams);
		}
		var promptValue = prompt switch {
			OidcPrompt.None => "none",
			OidcPrompt.Login => "login",
			OidcPrompt.Consent => "consent",
			OidcPrompt.SelectAccount => "select_account",
			_ => null
		};
		if (promptValue is not null) {
			requestOptions.TryAddAdditionalParameter("prompt", promptValue);
		}
		return requestOptions;
	}

}

[JsonSerializable(typeof(Dictionary<string, string>))]
internal sealed partial class LoginRequestJsonContext : JsonSerializerContext;
