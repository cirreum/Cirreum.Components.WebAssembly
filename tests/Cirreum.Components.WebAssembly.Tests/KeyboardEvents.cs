namespace Cirreum.Components.Tests;

using AngleSharp.Dom;
using Microsoft.AspNetCore.Components.Web;

/// <summary>
/// Key events as a browser sends them, where the code is the place of the key and not what it types.
/// </summary>
internal static class KeyboardEvents {

	private const string FocusCall = "Blazor._internal.domWrapper.focus";

	extension(IElement element) {

		public Task PressAsync(string key, bool ctrl = false) =>
			element.KeyDownAsync(new KeyboardEventArgs { Key = key, Code = CodeOf(key), CtrlKey = ctrl });

	}

	extension(BunitContext context) {

		/// <summary>How often a component moved the focus.</summary>
		public int FocusCount => context.JSInterop.Invocations[FocusCall].Count;

	}

	private static string CodeOf(string key) => key switch {
		" " => "Space",
		{ Length: 1 } => $"Key{key.ToUpperInvariant()}",
		_ => key
	};

}
