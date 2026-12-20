namespace Cirreum.Components;

using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using System.Threading;

public partial class FocusTrap : BaseAfterRenderComponent {
	private IJSInProcessObjectReference? module;
	private ElementReference firstItemRef;

	[Inject]
	private ILogger<FocusTrap> Logger { get; set; } = default!;

	[Parameter]
	public RenderFragment ChildContent { get; set; } = default!;

	/// <summary>
	/// Is the focus trap active.
	/// </summary>
	[Parameter]
	public bool IsActive { get; set; }

	/// <summary>
	/// Which element should receive focus when <see cref="IsActive"/>
	/// is <see langword="true"/>.
	/// </summary>
	[Parameter]
	public DefaultFocusType FocusType { get; set; }

	private bool hasFocusTrap;
	private bool previousIsActive;

	protected override async Task OnParametersSetAsync() {
		if (this.IsDisposed) {
			return;
		}

		// Check if IsActive changed
		if (this.IsActive != this.previousIsActive) {
			if (this.IsActive) {
				this.RunAfterRender(this.ActivateTrap);
			} else {
				this.DeactivateTrap();
			}
			this.previousIsActive = this.IsActive;
		}

		await base.OnParametersSetAsync();
	}

	private async Task ActivateTrap(CancellationToken cancellationToken = default) {

		if (this.IsDisposed || cancellationToken.IsCancellationRequested) {
			return;
		}

		// CRITICAL: Don't try to activate if IsActive is now false
		if (!this.IsActive) {
			return;
		}

		if (!this.hasFocusTrap && this.module is not null) {
			var added = this.module.Invoke<bool>("activate", this.ElementId, (int)this.FocusType);
			if (added) {
				this.hasFocusTrap = true;
				if (this.FocusType == DefaultFocusType.Default) {
					await this.firstItemRef.FocusAsync();
				}
			}
		}
	}

	private void DeactivateTrap() {
		if (this.hasFocusTrap) {
			this.hasFocusTrap = false;
			this.module?.InvokeVoid("deactivate", this.ElementId);
		}
	}

	protected override async Task OnAfterFirstRenderAsync() {
		if (this.IsDisposed) {
			return;
		}

		const string jsPath = "./_content/Cirreum.Components.WebAssembly/Components/FocusTrap/FocusTrap.razor.js";
		this.module = await this.JSRuntime.LoadScriptAsync(jsPath, this.Logger, this.DisposalToken);
	}

	protected override void Dispose(bool disposing) {
		if (disposing) {

			// Deactivate the trap before disposing the module
			this.DeactivateTrap();

			// Dispose the JS module
			this.module?.Dispose();
			this.module = null;

		}

		base.Dispose(disposing);
	}

}