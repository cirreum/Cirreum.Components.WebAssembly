namespace Cirreum.Components.Tests;

using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;

/// <summary>
/// The selector takes drops on its panel and on a named element, and pastes into a named element, without redrawing; can be cleared without an anchor, and
/// tells the application about every file it leaves out.
/// </summary>
public sealed class FileSelectorTests : ComponentTestContext {

	// The selector loads its script through the runtime, not the application's interop.
	public FileSelectorTests() =>
		this.JSInterop.Setup<IJSInProcessObjectReference>("import", _ => true).SetResult(this.Module);

	[Fact]
	public void Reset_clears_the_input_without_an_anchor() {
		var selector = this.Render<FileSelector>(p => p.Add(s => s.Id, "files"));

		selector.Instance.Reset();

		this.ModuleCalls.Should().Contain("clearInput");
	}

	[Fact]
	public void A_file_over_the_size_limit_is_reported() {
		List<string> accepted = [];
		List<string> failures = [];
		var selector = this.Render<FileSelector>(p => p
			.Add(s => s.Multiple, true)
			.Add(s => s.MaximumFileSize, 100)
			.Add(s => s.OnSelected, files => accepted.AddRange(files.Select(f => f.Name)))
			.Add(s => s.OnSelectionFailed, message => failures.Add(message)));

		selector.FindComponent<InputFile>().UploadFiles(
			InputFileContent.CreateFromText("small", "small.txt"),
			InputFileContent.CreateFromText(new string('x', 200), "large.txt"));

		accepted.Should().Equal("small.txt");
		failures.Should().ContainSingle().Which.Should().Contain("large.txt");
	}

	[Fact]
	public void Files_that_are_all_too_large_are_reported_and_not_selected() {
		var selected = false;
		List<string> failures = [];
		var selector = this.Render<FileSelector>(p => p
			.Add(s => s.Id, "files")
			.Add(s => s.MaximumFileSize, 100)
			.Add(s => s.OnSelected, _ => selected = true)
			.Add(s => s.OnSelectionFailed, message => failures.Add(message)));

		selector.FindComponent<InputFile>().UploadFiles(InputFileContent.CreateFromText(new string('x', 200), "large.txt"));

		selected.Should().BeFalse();
		failures.Should().ContainSingle().Which.Should().Contain("large.txt");
		this.ModuleCalls.Should().Contain("clearInput");
	}


	[Fact]
	public void The_panel_and_a_named_element_take_drops_in_the_script() {
		this.Render<FileSelector>(p => p.Add(s => s.Id, "files").Add(s => s.DropTargetId, "box"));

		this.DropHandlers("attachDropHandler").Should().Equal("files-zone>files", "box>files");
	}

	[Fact]
	public async Task The_drop_handlers_are_removed_with_the_selector() {
		this.Render<FileSelector>(p => p.Add(s => s.Id, "files").Add(s => s.DropTargetId, "box"));

		await this.DisposeComponentsAsync();

		this.DropHandlers("detachDropHandler").Should().Equal("files-zone", "box");
	}

	[Fact]
	public void A_named_element_takes_pasted_files_in_the_script() {
		this.Render<FileSelector>(p => p.Add(s => s.Id, "files").Add(s => s.PasteTargetId, "box"));

		this.DropHandlers("attachPasteHandler").Should().Equal("box>files");
	}

	[Fact]
	public async Task The_paste_handler_is_removed_with_the_selector() {
		this.Render<FileSelector>(p => p.Add(s => s.Id, "files").Add(s => s.PasteTargetId, "box"));

		await this.DisposeComponentsAsync();

		this.DropHandlers("detachPasteHandler").Should().Equal("box");
	}

	[Fact]
	public void Dragging_over_the_panel_does_not_go_through_dotnet() {
		var selector = this.Render<FileSelector>();

		selector.Markup.Should().NotContain("ondrag");
	}

	[Fact]
	public void A_file_of_a_type_that_is_not_accepted_is_reported() {
		List<string> accepted = [];
		List<string> failures = [];
		var selector = this.Render<FileSelector>(p => p
			.Add(s => s.Multiple, true)
			.Add(s => s.Accept, ".txt, image/*")
			.Add(s => s.OnSelected, files => accepted.AddRange(files.Select(f => f.Name)))
			.Add(s => s.OnSelectionFailed, message => failures.Add(message)));

		selector.FindComponent<InputFile>().UploadFiles(
			InputFileContent.CreateFromText("a", "notes.TXT", contentType: "text/plain"),
			InputFileContent.CreateFromText("b", "photo.png", contentType: "image/png"),
			InputFileContent.CreateFromText("c", "archive.zip", contentType: "application/zip"));

		accepted.Should().Equal("notes.TXT", "photo.png");
		failures.Should().ContainSingle().Which.Should().Contain("archive.zip").And.NotContain("photo.png");
	}

	[Fact]
	public void Several_files_on_a_single_file_selector_are_refused() {
		var selected = false;
		List<string> failures = [];
		var selector = this.Render<FileSelector>(p => p
			.Add(s => s.OnSelected, _ => selected = true)
			.Add(s => s.OnSelectionFailed, message => failures.Add(message)));

		selector.FindComponent<InputFile>().UploadFiles(
			InputFileContent.CreateFromText("a", "a.txt"),
			InputFileContent.CreateFromText("b", "b.txt"));

		selected.Should().BeFalse();
		failures.Should().ContainSingle();
	}

	[Fact]
	public void The_page_redraws_when_files_arrive() {
		var page = this.Render<FilesOnAPage>();

		page.FindComponent<InputFile>().UploadFiles(InputFileContent.CreateFromText("a", "a.txt"));

		page.Find("#files").TextContent.Should().Be("a.txt");
	}

	private IEnumerable<string> DropHandlers(string name) =>
		this.Module.ReceivedCalls()
			.Where(c => c.GetArguments().FirstOrDefault() as string == name)
			.Select(c => string.Join(">", ((object?[])c.GetArguments()[1]!).Select(a => a?.ToString())));

}
