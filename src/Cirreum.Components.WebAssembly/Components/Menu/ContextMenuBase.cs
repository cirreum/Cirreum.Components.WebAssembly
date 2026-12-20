namespace Cirreum.Components;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using System.Threading.Tasks;

/// <summary>
/// An abstract base class for use with a Button or
/// a Link that includes support for a context menu.
/// </summary>
/// <remarks>
/// Follows the menu button pattern yet is constrained to a Context (right-click) menu only.
/// https://www.w3.org/WAI/ARIA/apg/patterns/menu-button/
/// </remarks>
public abstract class ContextMenuBase : BaseAfterRenderComponent {

	private DotNetObjectReference<ContextMenuBase>? dotnetRef;
	private IJSInProcessObjectReference? module;
	private bool isConnected;
	protected Menu? MenuRef;
	private IMenuInternal? MenuInternal => MenuRef;

	protected string AriaIsDisabled => this.IsDisabled.ToAttributeValue();
	protected string AriaIsExpanded => this.IsMenuShowing.ToAttributeValue();
	private bool IsMenuShowing => this.MenuRef is not null && this.MenuRef.IsShowing;


	[Inject]
	IJSRuntime JSRuntime { get; set; } = default!;

	[Inject]
	private ILogger<ContextMenuBase> Logger { get; set; } = default!;

	/// <summary>
	/// The text to display for the button.
	/// </summary>
	[Parameter]
	public string? Content { get; set; }

	/// <summary>
	/// The custom content to display for the button.
	/// </summary>
	[Parameter]
	public RenderFragment? ContentTemplate { get; set; }

	/// <summary>
	/// The collection of menu items that make context menu.
	/// </summary>
	[Parameter, EditorRequired]
	public RenderFragment ChildContent { get; set; } = default!;

	[Parameter]
	public bool IsDisabled { get; set; }

	[Parameter]
	public EventCallback OnMenuShow { get; set; }

	[Parameter]
	public EventCallback OnMenuShown { get; set; }

	[Parameter]
	public EventCallback OnMenuHide { get; set; }

	[Parameter]
	public EventCallback OnMenuHidden { get; set; }

	[Parameter]
	public EventCallback<IMenuItem> OnItemSelected { get; set; }

	[Parameter]
	public EventCallback<MouseEventArgs> OnClicked { get; set; } = default!;

	[Parameter]
	public EventCallback<MouseEventArgs> OnDoubleClicked { get; set; } = default!;

	protected async Task ClickHandler(MouseEventArgs args) {

		if (args.Detail == 2) {
			if (this.OnDoubleClicked.HasDelegate) {
				await this.OnDoubleClicked.InvokeAsync(args);
			}
			return; // don't select on dbl click
		}

		try {
			if (args.Detail == 1 && this.OnClicked.HasDelegate) {
				await this.OnClicked.InvokeAsync(args);
			}
		} finally {
			if (this.IsMenuShowing) {
				await this.MenuRef!.CloseAsync();
			}
		}

	}
	protected async Task ToggleMenuAsync(MouseEventArgs e) {

		if (this.MenuRef is null) {
			return;
		}

		if (this.MenuRef.IsShowing) {
			await this.MenuRef.CloseAsync();
			return;
		}

		await this.MenuRef.ShowAsync(e.PageY, e.PageX);

	}

	protected override void OnInitialized() {
		base.OnInitialized();
		this.dotnetRef = DotNetObjectReference.Create(this);
	}
	protected async override Task OnAfterRenderAsync(bool firstRender) {

		await base.OnAfterRenderAsync(firstRender);

		if (firstRender) {
			const string jsPath = $"./_content/Cirreum.Components.WebAssembly/Components/Menu/{nameof(ContextMenuButton)}.razor.js";
			this.module = await this.JSRuntime.LoadScriptAsync(jsPath, this.Logger, this.DisposalToken);
		}

		if (this.module is null) {
			return;
		}

		if (this.IsDisabled) {
			if (this.isConnected) {
				this.module.InvokeVoid(
					"Disconnect",
					this.ElementId);
				this.isConnected = false;
			}
			return;
		}

		if (this.isConnected is false) {
			this.module.InvokeVoid(
				"Connect",
				this.ElementId,
				this.dotnetRef);
			this.isConnected = true;
		}

	}

	protected override void Dispose(bool disposing) {
		this.module?.InvokeVoid("Disconnect", this.ElementId);
		this.dotnetRef?.Dispose();
		this.module?.Dispose();
		base.Dispose(disposing);
	}

	[JSInvokable]
	public Task HandleArrowUpKey() => this.RunAndReportAsync(async () => {
		if (this.IsMenuShowing) {
			await this.MenuInternal!.FocusLastAsync();
			return;
		}
		await this.MenuRef!.ShowAsync(-1, -1);
	});
	[JSInvokable]
	public Task HandleArrowDownKey() => this.RunAndReportAsync(async () => {
		if (this.IsMenuShowing) {
			await this.MenuInternal!.FocusFirstAsync();
			return;
		}
		await this.MenuRef!.ShowAsync(-1, -1);
	});
	[JSInvokable]
	public Task HandleEscapeKey() => this.RunAndReportAsync(async () => {
		if (this.IsMenuShowing) {
			await this.MenuRef!.CloseAsync();
		}
	});
	[JSInvokable]
	public Task HandleEnterOrSpace() => this.RunAndReportAsync(async () => {
		await this.ClickHandler(new MouseEventArgs() { Detail = 1 });
	});

}