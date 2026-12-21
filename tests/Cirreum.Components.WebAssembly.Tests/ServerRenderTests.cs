namespace Cirreum.Components.Tests;

using Cirreum.Components.Authentication;
using Cirreum.Components.Interop;
using Cirreum.Extensions;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.JSInterop;
using System.Reflection;

/// <summary>
/// A server renders a page once before the browser takes over. A component must get through that
/// render without calling the browser.
/// </summary>
public sealed class ServerRenderTests {

	[Theory]
	[InlineData(nameof(DialogContainer))]
	[InlineData(nameof(FileSelector))]
	[InlineData(nameof(MenuContainer))]
	[InlineData(nameof(Popover))]
	[InlineData(nameof(ScrollToTop))]
	[InlineData(nameof(Tabs))]
	[InlineData(nameof(ToastContainer))]
	[InlineData("Spinners")]
	[InlineData(nameof(CopyToClipboardButton))]
	[InlineData(nameof(ScrollbarBehavior))]
	[InlineData(nameof(TooltipContainer))]
	[InlineData("MenuItems")]
	[InlineData(nameof(RedirectToLogin))]
	[InlineData(nameof(RedirectToLoginPrompt))]
	[InlineData(nameof(RedirectToUnauthorized))]
	public async Task A_component_renders_without_a_browser(string component) {
		var render = () => RenderOnServerAsync(component);

		await render.Should().NotThrowAsync();
	}

	[Theory]
	[InlineData(nameof(Accordion))]
	[InlineData(nameof(Checkbox))]
	[InlineData(nameof(CollapseCard))]
	[InlineData(nameof(ContextMenuButton))]
	[InlineData(nameof(ContextMenuLink))]
	[InlineData(nameof(Dialog))]
	[InlineData("Dropdown")]
	[InlineData(nameof(FocusTrap))]
	[InlineData("NavListDropdown")]
	[InlineData(nameof(TextSearch))]
	[InlineData(nameof(Tooltip))]
	[InlineData(nameof(TreeView))]
	[InlineData(nameof(Collapse))]
	[InlineData(nameof(ContentLoader))]
	[InlineData(nameof(CounterBadge))]
	[InlineData(nameof(Progress))]
	[InlineData(nameof(MultipleSelector))]
	[InlineData(nameof(NavList))]
	[InlineData(nameof(Switch))]
	[InlineData("RadioGroup")]
	[InlineData("DropdownItems")]
	[InlineData(nameof(TabsFooter))]
	[InlineData(nameof(TreeViewHeaderNode))]
	[InlineData("DialogSections")]
	[InlineData("DataGridTemplates")]
	[InlineData("OpenedDialogs")]
	[InlineData(nameof(LoginButton))]
	public async Task A_component_shows_its_content_without_a_browser(string component) {
		var html = await RenderOnServerAsync(component);

		html.Should().Contain("Content");
	}

	[Fact]
	public async Task A_grid_shows_its_rows_sorted_without_a_browser() {
		var html = await RenderOnServerAsync("DataGrid");

		html.Should().NotContain("No records to display");
		html.IndexOf("Cat").Should().BeGreaterThan(0);
		html.IndexOf("Cat").Should().BeLessThan(html.IndexOf("Ben"));
		html.IndexOf("Ben").Should().BeLessThan(html.IndexOf("Ann"));
	}

	[Fact]
	public void Every_component_has_a_server_render_case() {
		var components = typeof(Dialog).Assembly.GetExportedTypes()
			.Where(t => t.IsClass && !t.IsAbstract && typeof(IComponent).IsAssignableFrom(t))
			.Select(t => t.Name.Split('`')[0]);

		var listed = ServerRenderSample.Drawn
			.Concat(ServerRenderSample.DrawnWhenTheUserActs)
			.Concat(ServerRenderSample.BrowserOnly);

		string.Join(" ", components.Except(listed).Order()).Should().BeEmpty("each needs a case in ServerRenderSample");
	}

	[Fact]
	public async Task Tabs_show_their_tabs_the_active_panel_and_the_footer_without_a_browser() {
		var html = await RenderOnServerAsync(nameof(TabsFooter));

		html.Should().Contain("First label").And.Contain("Second label").And.Contain("Footer");
		html.Should().Contain("Second content");
		html.Should().MatchRegex(@"<button[^>]*class=""[^""]*active[^""]*""[^>]*>\s*Second label");
	}

	private static async Task<string> RenderOnServerAsync(string component) {
		var services = new ServiceCollection();
		services.AddLogging();
		services.AddCoreComponents();
		services.AddSingleton(DispatchProxy.Create<IJSAppModule, NoBrowser>());
		services.AddSingleton(DispatchProxy.Create<IJSRuntime, NoBrowser>());
		services.AddSingleton<NavigationManager, ServerNavigationManager>();
		services.AddSingleton(Substitute.For<IClickDetectorService>());

		await using var provider = services.BuildServiceProvider();
		await using var renderer = new HtmlRenderer(provider, NullLoggerFactory.Instance);

		return await renderer.Dispatcher.InvokeAsync(async () => {
			var output = await renderer.RenderComponentAsync<ServerRenderSample>(
				ParameterView.FromDictionary(new Dictionary<string, object?> {
					[nameof(ServerRenderSample.Component)] = component
				}));
			return output.ToHtmlString();
		});
	}

}
