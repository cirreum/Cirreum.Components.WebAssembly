namespace Cirreum.Components.Tests;

using AngleSharp.Dom;
using Microsoft.AspNetCore.Components.Web;

/// <summary>
/// The tree follows the W3C tree view pattern: one node takes part in the tab order, and keys move between the nodes.
/// </summary>
public sealed class TreeViewKeyboardTests : ComponentTestContext {

	private TreeViewModel? _selected;

	[Fact]
	public void The_tab_key_enters_at_the_first_node() {
		var tree = this.RenderNodes();

		TabStops(tree).Should().Equal("Documents");
	}

	[Fact]
	public void The_tab_key_skips_a_disabled_node() {
		var tree = this.RenderNodes(firstIsDisabled: true);

		TabStops(tree).Should().Equal("Pictures");
	}

	[Fact]
	public void The_tab_key_enters_at_the_selected_node() {
		var tree = this.RenderNodes();

		Node(tree, "Pictures").Click(new MouseEventArgs { Detail = 1 });

		TabStops(tree).Should().Equal("Pictures");
	}

	[Fact]
	public void The_tab_key_enters_at_the_closed_node_that_hides_the_selected_one() {
		var tree = this.RenderNodes();
		tree.Find(".expando").Click();
		Node(tree, "Invoices").Click(new MouseEventArgs { Detail = 1 });
		TabStops(tree).Should().Equal("Invoices");

		tree.Find(".expando").Click();

		TabStops(tree).Should().Equal("Documents");
	}

	[Fact]
	public void Only_the_focused_node_is_in_the_tab_order_so_the_next_tab_leaves_the_tree() {
		var tree = this.RenderNodes();
		Node(tree, "Pictures").Click(new MouseEventArgs { Detail = 1 });

		Node(tree, "Documents").FocusIn();
		TabStops(tree).Should().Equal("Documents");

		Node(tree, "Documents").FocusOut();
		TabStops(tree).Should().Equal("Pictures");
	}

	[Fact]
	public async Task The_tab_key_is_left_to_the_browser() {
		var tree = this.RenderNodes();

		await Node(tree, "Documents").PressAsync("Tab");

		this.JSApp.DidNotReceiveWithAnyArgs().FocusElement(default(string)!, default);
		tree.Markup.Should().NotContain("onkeydown:preventdefault");
	}

	[Fact]
	public async Task Home_and_end_go_to_the_first_and_last_visible_node() {
		var tree = this.RenderNodes();

		await Node(tree, "Documents").PressAsync("End");
		this.AssertFocused(tree, "Videos");

		await Node(tree, "Videos").PressAsync("Home");
		this.AssertFocused(tree, "Documents");
	}

	[Fact]
	public async Task End_goes_into_an_open_node() {
		var tree = this.RenderNodes();
		tree.FindAll(".expando.expandable").Last().Click();

		await Node(tree, "Documents").PressAsync("End");

		this.AssertFocused(tree, "Holidays");
	}

	[Theory]
	[InlineData(" ")]
	[InlineData("Enter")]
	public async Task Space_and_enter_select_the_node(string key) {
		var tree = this.RenderNodes();

		await Node(tree, "Pictures").PressAsync(key);

		(this._selected?.Name).Should().Be("Pictures");
	}

	[Fact]
	public async Task A_letter_goes_to_the_next_node_that_starts_with_it() {
		var tree = this.RenderNodes();

		await Node(tree, "Documents").PressAsync("p");

		this.AssertFocused(tree, "Pictures");
		this._selected.Should().BeNull();
	}

	[Fact]
	public async Task A_shortcut_of_the_browser_is_not_a_letter() {
		var tree = this.RenderNodes();

		await Node(tree, "Documents").PressAsync("p", ctrl: true);

		this.FocusCount.Should().Be(0);
	}

	[Theory]
	[InlineData("Folders", "Folders")]
	[InlineData("", "treeview")]
	[InlineData(null, "treeview")]
	public void The_tree_itself_has_the_label(string? label, string expected) {
		var tree = this.RenderNodes();

		tree.Render(p => p.Add(t => t.AriaLabel, label));

		tree.Find("[role=tree]").GetAttribute("aria-label").Should().Be(expected);
	}

	private IRenderedComponent<TreeView> RenderNodes(bool firstIsDisabled = false) =>
		this.Render<TreeView>(p => p
			.Add(t => t.Model, [
				new() { Name = "Documents", IsDisabled = firstIsDisabled, Children = [new() { Name = "Letters" }, new() { Name = "Invoices" }] },
				new() { Name = "Pictures" },
				new() { Name = "Videos", Children = [new() { Name = "Holidays" }] }])
			.Add(t => t.OnNodeSelected, node => this._selected = node));

	private void AssertFocused(IRenderedComponent<TreeView> tree, string name) {
		this.FocusCount.Should().BePositive();
		tree.Render();
		tree.Find("[role=tree]").GetAttribute("aria-activedescendant").Should().Be(Node(tree, name).ParentElement!.Id);
	}

	private static IElement Node(IRenderedComponent<TreeView> tree, string name) =>
		tree.Find($"[role=treeitem][aria-label={name}] > div");

	private static IEnumerable<string?> TabStops(IRenderedComponent<TreeView> tree) =>
		tree.FindAll("[tabindex='0']").Select(n => n.ParentElement!.GetAttribute("aria-label"));

}
