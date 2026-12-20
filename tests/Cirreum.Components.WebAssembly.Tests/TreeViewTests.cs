namespace Cirreum.Components.Tests;

using Microsoft.AspNetCore.Components.Web;

/// <summary>
/// The application hears of every node that the user expands or collapses, whichever node is selected.
/// </summary>
public sealed class TreeViewTests : ComponentTestContext {

	private readonly List<string> _events = [];

	[Theory]
	[InlineData(null)]
	[InlineData("Parent")]
	[InlineData("Child")]
	[InlineData("Other")]
	public void Expanding_and_collapsing_a_node_is_always_reported_once(string? selected) {
		var tree = this.RenderNodes();

		tree.Find(".expando").Click();
		if (selected is not null) {
			tree.Find($"[role=treeitem][aria-label={selected}] > div").Click(new MouseEventArgs { Detail = 1 });
		}
		tree.Find(".expando").Click();

		this._events.Should().Equal("expanded Parent", "collapsed Parent");
	}

	[Fact]
	public void The_arrow_keys_are_reported_like_a_click() {
		var tree = this.RenderNodes();

		tree.Find("[aria-label=Parent] > div").KeyDown(new KeyboardEventArgs { Key = "ArrowRight", Code = "ArrowRight" });
		tree.Find("[aria-label=Parent]").GetAttribute("aria-expanded").Should().Be("true");
		tree.Find("[aria-label=Parent] > div").KeyDown(new KeyboardEventArgs { Key = "ArrowLeft", Code = "ArrowLeft" });
		tree.Find("[aria-label=Parent]").GetAttribute("aria-expanded").Should().Be("false");

		this._events.Should().Equal("expanded Parent", "collapsed Parent");
	}

	private IRenderedComponent<TreeView> RenderNodes() =>
		this.Render<TreeView>(p => p
			.Add(t => t.Model, [
				new() { Name = "Parent", Children = [new() { Name = "Child" }] },
				new() { Name = "Other" }])
			.Add(t => t.OnNodeExpanded, node => this._events.Add($"expanded {node?.Name}"))
			.Add(t => t.OnNodeCollapsed, node => this._events.Add($"collapsed {node?.Name}")));

}
