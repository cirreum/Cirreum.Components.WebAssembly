namespace Cirreum.Components;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;

public partial class ScrollToTop {

	private IJSInProcessObjectReference? module;
	private DotNetObjectReference<ScrollToTop>? dotNetRef;
	private bool isVisible = false;
	private readonly string instanceId = IdGenerator.Next;

	[Inject]
	private ILogger<ScrollToTop> Logger { get; set; } = default!;

	[Parameter] public string CssClass { get; set; } = "scroll-to-top";

	[Parameter] public string Style { get; set; } = "";

	[Parameter] public int ShowAfterPixels { get; set; } = 300;

	[Parameter] public RenderFragment? ChildContent { get; set; }

	/// <summary>
	/// Bootstrap color variant for the button.
	/// </summary>
	[Parameter] public ButtonColor Color { get; set; } = ButtonColor.Primary;

	[Parameter(CaptureUnmatchedValues = true)]
	public Dictionary<string, object>? AdditionalAttributes { get; set; }

	protected override async Task OnAfterFirstRenderAsync() {
		if (this.IsDisposed) {
			return;
		}

		const string jsPath = "./_content/Cirreum.Components.WebAssembly/Components/ScrollToTop/ScrollToTop.razor.js";
		this.module = await this.JSRuntime.LoadScriptAsync(jsPath, this.Logger, this.DisposalToken);
		if (this.module is null) {
			return;
		}

		this.dotNetRef = DotNetObjectReference.Create(this);
		this.module.InvokeVoid("initialize", this.instanceId, this.dotNetRef, this.ShowAfterPixels);
	}

	[JSInvokable]
	public void UpdateVisibility(bool visible) {
		if (this.isVisible != visible) {
			this.isVisible = visible;
			this.StateHasChanged();
		}
	}

	private string ComputedCss => CssBuilder
		.Default(this.CssClass)
			.AddClass("btn", when: this.Color != ButtonColor.None)
			.AddClass(this.Color.ToName(), when: this.Color != ButtonColor.None)
			.AddClass("visible", when: this.isVisible)
		.Build();

	private string ComputedStyle => StyleBuilder
		.Empty()
			.AddStyleIfNotEmpty(this.Style)
		.Build();

	private async Task ScrollTop(MouseEventArgs args) {
		if (this.module != null) {
			await this.module.InvokeVoidAsync("scrollToTop");
		}
	}

	protected override void Dispose(bool disposing) {
		this.module?.InvokeVoid("dispose", this.instanceId);
		this.module?.Dispose();
		this.dotNetRef?.Dispose();
		base.Dispose(disposing);
	}

}