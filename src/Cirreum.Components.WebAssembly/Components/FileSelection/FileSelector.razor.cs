namespace Cirreum.Components;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using System.Threading.Tasks;

public partial class FileSelector : IAsyncDisposable {

	[Inject]
	protected IJSRuntime JSRuntime { get; set; } = default!;
	private IJSInProcessObjectReference? module;

	[Inject]
	private ILogger<FileSelector> Logger { get; set; } = default!;

	/// <summary>
	/// Gets or sets the elements unique identifier.
	/// </summary>
	[Parameter]
	public string? Id { get; set; } = IdGenerator.Next;

	private string? ZoneId => this.Id.HasValue() ? $"{this.Id}-zone" : null;

	/// <summary>
	/// Clear the input selection box.
	/// </summary>
	public void Reset() {
		this.module?.InvokeVoid("clearInput", this.Id);
	}

	/// <summary>
	/// Gets or sets a value indicating whether the Drag/Drop zone is visible.
	/// Default is true.
	/// </summary>
	[Parameter]
	public bool DragDropZoneVisible { get; set; } = true;

	/// <summary>
	/// Optional CSS class names. If given, these will be included in the class attribute of the component.
	/// </summary>
	[Parameter]
	public virtual string? Class { get; set; } = null;

	protected string? ClassValue => CssBuilder
		.Default("inputfile-container")
			.AddClassIfNotEmpty(this.Class)
		.Build();

	/// <summary>
	/// Optional in-line styles. If given, these will be included in the style attribute of the component.
	/// </summary>
	[Parameter]
	public virtual string? Style { get; set; } = null;

	protected string? StyleValue => StyleBuilder.Empty()
			.AddStyleIfNotEmpty(this.Style)
			.AddStyle("display", "none", () => !this.DragDropZoneVisible)
		.Build();

	/// <summary>
	/// Gets or sets the identifier of the source component clickable by the end user.
	/// </summary>
	[Parameter]
	public string AnchorId { get; set; } = string.Empty;

	/// <summary>
	/// The id of another element that takes dropped files for the selector, as its own panel does. Files dropped
	/// anywhere on it are handled as if they had been picked. The element has to exist when the selector first renders.
	/// </summary>
	/// <remarks>
	/// Only drags that carry files are taken, so text dragged into a text box still reaches it. While files are over
	/// the element it has a <c>drop-files</c> attribute, for styling.
	/// </remarks>
	[Parameter]
	public string DropTargetId { get; set; } = string.Empty;

	/// <summary>
	/// The id of an element that takes pasted files for the selector, such as a message box. Files pasted while it has
	/// the focus are handled as if they had been picked. The element has to exist when the selector first renders.
	/// </summary>
	/// <remarks>
	/// A paste that carries text is left to the element, even when it carries files too, as one copied from an office
	/// application does.
	/// </remarks>
	[Parameter]
	public string PasteTargetId { get; set; } = string.Empty;

	/// <summary>
	/// To enable multiple file selection and upload, set the Multiple property to true.
	/// Set <see cref="MaximumFileCount"/> to change the number of allowed files.
	/// </summary>
	[Parameter]
	public bool Multiple { get; set; } = false;

	/// <summary>
	/// To select multiple files, set the maximum number of files allowed to be uploaded.
	/// Default value is 10.
	/// </summary>
	[Parameter]
	public int MaximumFileCount { get; set; } = 10;

	/// <summary>
	/// Gets or sets the maximum size of a file to be uploaded (in bytes).
	/// Default value is 10 MB.
	/// </summary>
	[Parameter]
	public long MaximumFileSize { get; set; } = 10 * 1024 * 1024;

	/// <summary>
	/// Gets or sets the filter for what file types the user can pick from the file input dialog box.
	/// Example: ".gif, .jpg, .png, .doc", "audio/*", "video/*", "image/*"
	/// See <see href="https://developer.mozilla.org/en-US/docs/Web/HTML/Attributes/accept">https://developer.mozilla.org/en-US/docs/Web/HTML/Attributes/accept</see>
	/// for more information.
	/// </summary>
	/// <remarks>
	/// Browsers apply the filter to the file dialog only, so the selector checks picked and dropped files too and
	/// reports the others through <see cref="OnSelectionFailed"/>.
	/// </remarks>
	[Parameter]
	public string Accept { get; set; } = string.Empty;

	/// <summary>
	/// Disables the form control, ensuring it doesn't participate in form submission.
	/// </summary>
	[Parameter]
	public bool Disabled { get; set; }

	/// <summary>
	/// Gets or sets the child content of the component.
	/// </summary>
	[Parameter]
	public RenderFragment? ChildContent { get; set; }

	/// <summary>
	/// Receives the files that were picked, dropped or pasted and passed the checks.
	/// </summary>
	/// <remarks>
	/// Read the files before the next selection, or keep what you read: a new selection replaces the files the browser
	/// holds, so files from an earlier one can no longer be opened. Pass your size limit to
	/// <see cref="IBrowserFile.OpenReadStream(long, CancellationToken)"/>, usually <see cref="MaximumFileSize"/>: without
	/// it a file over 500 KB throws.
	/// </remarks>
	[Parameter]
	public EventCallback<List<IBrowserFile>> OnSelected { get; set; }

	/// <summary>
	/// Raised when the user closes the file dialog without picking a file.
	/// </summary>
	[Parameter]
	public EventCallback OnCanceled { get; set; }

	/// <summary>
	/// Receives a message, with the file names, for files that were left out: too many, too large or of a type that
	/// <see cref="Accept"/> does not allow.
	/// </summary>
	[Parameter]
	public EventCallback<string> OnSelectionFailed { get; set; }

	private EventCallback<InputFileChangeEventArgs> OnInputFileChange { get; set; }

	private Task OnFileSelectionCanceled() => this.OnCanceled.InvokeAsync();

	private async Task OnFileSelectedChanged(InputFileChangeEventArgs e) {

		var maximumCount = this.Multiple ? this.MaximumFileCount : 1;
		if (e.FileCount > maximumCount) {
			this.Reset();
			await this.OnSelectionFailed.InvokeAsync("File(s) selected, exceeded the maximum allowed.");
			return;
		}

		if (e.FileCount == 0) {
			await this.OnCanceled.InvokeAsync();
			return;
		}

		var allFiles = e.GetMultipleFiles(maximumCount);
		List<string> wrongType = [.. allFiles.Where(f => !this.IsAccepted(f)).Select(f => f.Name)];
		List<string> tooLarge = [.. allFiles.Where(f => this.IsAccepted(f) && f.Size > this.MaximumFileSize).Select(f => f.Name)];
		List<IBrowserFile> acceptedFiles = [.. allFiles.Where(f => this.IsAccepted(f) && f.Size <= this.MaximumFileSize)];

		if (wrongType.Count > 0) {
			await this.OnSelectionFailed.InvokeAsync($"File(s) of a type that is not accepted were left out: {string.Join(", ", wrongType)}");
		}
		if (tooLarge.Count > 0) {
			await this.OnSelectionFailed.InvokeAsync($"File(s) larger than the maximum allowed were left out: {string.Join(", ", tooLarge)}");
		}
		if (acceptedFiles.Count == 0) {
			// Clear the input, so that the same files can be chosen again.
			this.Reset();
			return;
		}
		await this.OnSelected.InvokeAsync(acceptedFiles);

	}

	// The same rules as the accept attribute: an extension, a type such as image/png, or a group such as image/*.
	private bool IsAccepted(IBrowserFile file) {
		if (string.IsNullOrWhiteSpace(this.Accept)) {
			return true;
		}
		foreach (var token in this.Accept.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)) {
			if (token.StartsWith('.')) {
				if (file.Name.EndsWith(token, StringComparison.OrdinalIgnoreCase)) {
					return true;
				}
			} else if (token.EndsWith("/*", StringComparison.Ordinal)) {
				if (file.ContentType.StartsWith(token[..^1], StringComparison.OrdinalIgnoreCase)) {
					return true;
				}
			} else if (string.Equals(file.ContentType, token, StringComparison.OrdinalIgnoreCase)) {
				return true;
			}
		}
		return false;
	}

	protected override async Task OnAfterFirstRenderAsync() {
		// Reset needs the script even without an anchor.
		if (this.Id.HasValue()) {
			const string jsPath = "./_content/Cirreum.Components.WebAssembly/Components/FileSelection/FileSelector.razor.js";
			this.module = await this.JSRuntime.LoadScriptAsync(jsPath, this.Logger, this.DisposalToken);
			if (this.AnchorId.HasValue()) {
				this.module?.InvokeVoid("attachClickHandler", this.AnchorId, this.Id);
			}
			this.module?.InvokeVoid("attachDropHandler", this.ZoneId, this.Id);
			if (this.DropTargetId.HasValue()) {
				this.module?.InvokeVoid("attachDropHandler", this.DropTargetId, this.Id);
			}
			if (this.PasteTargetId.HasValue()) {
				this.module?.InvokeVoid("attachPasteHandler", this.PasteTargetId, this.Id);
			}
		}
	}

	protected override void Dispose(bool disposing) {
		if (this.AnchorId.HasValue()) {
			this.module?.InvokeVoid("detachClickHandler", this.AnchorId);
		}
		if (this.ZoneId is not null) {
			this.module?.InvokeVoid("detachDropHandler", this.ZoneId);
		}
		if (this.DropTargetId.HasValue()) {
			this.module?.InvokeVoid("detachDropHandler", this.DropTargetId);
		}
		if (this.PasteTargetId.HasValue()) {
			this.module?.InvokeVoid("detachPasteHandler", this.PasteTargetId);
		}
		this.module?.Dispose();
		base.Dispose(disposing);
	}

}