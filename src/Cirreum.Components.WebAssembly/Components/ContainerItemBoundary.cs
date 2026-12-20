namespace Cirreum.Components;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

/// <summary>
/// Surrounds one item of a container, such as a dialog, so that an item that breaks leaves the container and the other
/// items alone. The item disappears, and the container decides what becomes of the error.
/// </summary>
internal sealed class ContainerItemBoundary : ErrorBoundaryBase {

	/// <summary>
	/// Receives the error. It has to remove the item and to report the error.
	/// </summary>
	[Parameter, EditorRequired]
	public Func<Exception, Task> OnError { get; set; } = default!;

	/// <summary>
	/// Renders an item in its boundary. Razor markup cannot use a component that is not public.
	/// </summary>
	public static void Render(RenderTreeBuilder builder, object key, Func<Exception, Task> onError, RenderFragment item) {
		builder.OpenComponent<ContainerItemBoundary>(0);
		builder.SetKey(key);
		builder.AddComponentParameter(1, nameof(OnError), onError);
		builder.AddComponentParameter(2, nameof(ChildContent), item);
		builder.CloseComponent();
	}

	/// <inheritdoc/>
	protected override Task OnErrorAsync(Exception exception) => this.OnError(exception);

	/// <inheritdoc/>
	protected override void BuildRenderTree(RenderTreeBuilder builder) {
		if (this.CurrentException is null) {
			builder.AddContent(0, this.ChildContent);
		}
	}

}
