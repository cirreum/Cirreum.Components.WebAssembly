namespace Cirreum.Components.Tests;

using Microsoft.AspNetCore.Components.Web;

/// <summary>
/// Enter searches at once, and the search that typing had scheduled does not run again afterwards.
/// </summary>
public sealed class TextSearchTests : ComponentTestContext {

	[Fact]
	public async Task Enter_after_typing_searches_once() {
		List<string> searches = [];
		var search = this.Render<TextSearch>(p => p
			.Add(s => s.DebounceDelay, 50)
			.Add(s => s.OnSearchChanged, (string value) => searches.Add(value)));

		search.Find("input").Input("abc");
		search.Find("input").KeyPress(new KeyboardEventArgs { Key = "Enter" });
		await Task.Delay(300);

		searches.Should().Equal("abc");
	}

	[Fact]
	public async Task Typing_alone_searches_once_after_the_delay() {
		List<string> searches = [];
		var search = this.Render<TextSearch>(p => p
			.Add(s => s.DebounceDelay, 50)
			.Add(s => s.OnSearchChanged, (string value) => searches.Add(value)));

		search.Find("input").Input("abc");
		await Task.Delay(300);

		searches.Should().Equal("abc");
	}

}
