namespace Cirreum.Components.Tests;

using Microsoft.AspNetCore.Components.Web;

/// <summary>
/// The tree follows its data: a node that arrives selected is selected, <c>AutoExpandAll</c> shows the branches open, and a
/// removed node takes the selection with it.
/// </summary>
public sealed class TreeViewDataTests : ComponentTestContext {

	private readonly List<string?> _selected = [];
	private readonly TaskCompletionSource _reported = new(TaskCreationOptions.RunContinuationsAsynchronously);

	[Fact]
	public async Task A_selected_node_in_data_that_arrives_late_is_selected_and_shown() {
		var tree = this.RenderData([]);

		tree.Render(p => p.Add(t => t.Model, [Branch("Parent", Leaf("Child", selected: true))]));

		await this._reported.Task.WaitAsync(TimeSpan.FromSeconds(3));
		this._selected.Should().Equal("Child");
		Node(tree, "Child").GetAttribute("aria-selected").Should().Be("true");
		Node(tree, "Parent").GetAttribute("aria-expanded").Should().Be("true");
	}

	[Fact]
	public void AutoExpandAll_shows_the_branches_open() {
		var tree = this.RenderData([Branch("Parent", Branch("Middle", Leaf("Child")))], autoExpandAll: true);

		tree.WaitForAssertion(() => Expanded(tree).Should().Equal("true", "true"));
		tree.FindAll("ul[role=group]").Should().AllSatisfy(g => g.ClassList.Should().Contain("expanded"));
	}

	[Fact]
	public void AutoExpandAll_opens_data_that_arrives_late() {
		var tree = this.RenderData([], autoExpandAll: true);

		tree.Render(p => p.Add(t => t.Model, [Branch("Parent", Leaf("Child"))]));

		tree.WaitForAssertion(() => Expanded(tree).Should().Equal("true"));
	}

	[Fact]
	public void AutoExpandAll_leaves_a_branch_the_user_closed_when_the_page_redraws() {
		List<TreeViewModel> model = [Branch("Parent", Leaf("Child"))];
		var tree = this.RenderData(model, autoExpandAll: true);
		tree.WaitForAssertion(() => Expanded(tree).Should().Equal("true"));
		tree.Find(".expando").Click();

		tree.Render(p => p.Add(t => t.Model, model));

		Expanded(tree).Should().Equal("false");
	}

	[Fact]
	public void Removing_the_selected_node_clears_the_selection_and_its_mark_on_the_parent() {
		var child = Leaf("Child");
		var tree = this.RenderData([Branch("Parent", child, Leaf("Sibling"))]);
		tree.Find(".expando").Click();
		Select(tree, "Child");

		tree.InvokeAsync(() => tree.Instance.RemoveNode(child)).Result.Should().BeTrue();

		tree.WaitForAssertion(() => this._selected.Should().Equal("Child", null));
		tree.FindAll("[aria-label=Child]").Should().BeEmpty();
		tree.FindAll(".node-has-active").Should().BeEmpty();
		tree.FindAll("[aria-selected=true]").Should().BeEmpty();
	}

	[Fact]
	public void Removing_a_branch_that_holds_the_selection_clears_it() {
		var parent = Branch("Parent", Leaf("Child"));
		var tree = this.RenderData([parent, Leaf("Other")]);
		tree.Find(".expando").Click();
		Select(tree, "Child");

		tree.InvokeAsync(() => tree.Instance.RemoveNode(parent)).Result.Should().BeTrue();

		tree.WaitForAssertion(() => this._selected.Should().Equal("Child", null));
		tree.FindAll("[aria-label=Parent]").Should().BeEmpty();
		tree.FindAll("[aria-selected=true]").Should().BeEmpty();
	}

	[Fact]
	public void A_removed_top_level_node_leaves_the_tree() {
		var other = Leaf("Other");
		var tree = this.RenderData([Leaf("First"), other]);

		tree.InvokeAsync(() => tree.Instance.RemoveNode(other)).Result.Should().BeTrue();

		tree.FindAll("[role=treeitem]").Select(n => n.GetAttribute("aria-label")).Should().Equal("First");
	}

	private IRenderedComponent<TreeView> RenderData(List<TreeViewModel> model, bool autoExpandAll = false) =>
		this.Render<TreeView>(p => p
			.Add(t => t.Model, model)
			.Add(t => t.AutoExpandAll, autoExpandAll)
			.Add(t => t.OnNodeSelected, node => {
				this._selected.Add(node?.Name);
				this._reported.TrySetResult();
			}));

	private static TreeViewModel Branch(string name, params TreeViewModel[] children) =>
		new() { Name = name, Children = [.. children] };

	private static TreeViewModel Leaf(string name, bool selected = false) =>
		new() { Name = name, IsSelected = selected };

	private static void Select(IRenderedComponent<TreeView> tree, string name) =>
		Node(tree, name).QuerySelector("div")!.Click(new MouseEventArgs { Detail = 1 });

	private static AngleSharp.Dom.IElement Node(IRenderedComponent<TreeView> tree, string name) =>
		tree.Find($"[role=treeitem][aria-label={name}]");

	private static IEnumerable<string?> Expanded(IRenderedComponent<TreeView> tree) =>
		tree.FindAll("[role=treeitem]")
			.Where(n => n.QuerySelector("ul[role=group]") is not null)
			.Select(n => n.GetAttribute("aria-expanded"));

}
