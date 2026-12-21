namespace Cirreum.Components.Tests;

using System.Globalization;

/// <summary>
/// Sets the culture and the UI culture for the current test, and puts the old ones back.
/// </summary>
public sealed class CultureScope : IDisposable {

	private readonly CultureInfo _culture = CultureInfo.CurrentCulture;
	private readonly CultureInfo _uiCulture = CultureInfo.CurrentUICulture;

	public CultureScope(string culture, string uiCulture) {
		CultureInfo.CurrentCulture = new(culture);
		CultureInfo.CurrentUICulture = new(uiCulture);
	}

	public void Dispose() {
		CultureInfo.CurrentCulture = this._culture;
		CultureInfo.CurrentUICulture = this._uiCulture;
	}

}
