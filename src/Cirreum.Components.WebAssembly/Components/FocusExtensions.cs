namespace Cirreum.Components;

using Cirreum.Components.Interop;

internal static class FocusExtensions {

	extension(IJSAppModule js) {

		/// <summary>
		/// Whether an element has the focus. After a click on open space, none has.
		/// </summary>
		public bool AnyElementHasFocus() => js.GetBoundingClientRect(":focus") is not null;

	}

}
