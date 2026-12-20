namespace Cirreum.Components.Samples;

using Cirreum.Storage;
using Microsoft.JSInterop;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

/// <summary>
/// The browser's session storage, for the components that remember something.
/// </summary>
public sealed class SampleSessionStorage(IJSRuntime js) : ISessionStorageService {

	public ValueTask InitializeAsync() => ValueTask.CompletedTask;

	public Task ClearAsync() => js.InvokeVoidAsync("sessionStorage.clear").AsTask();

	public async Task<T?> GetItemAsync<T>(string key) =>
		await this.GetItemAsStringAsync(key) is { } json ? JsonSerializer.Deserialize<T>(json) : default;

	public async Task<T?> GetItemAsync<T>(string key, JsonTypeInfo<T> typeInfo) =>
		await this.GetItemAsStringAsync(key) is { } json ? JsonSerializer.Deserialize(json, typeInfo) : default;

	public Task<string?> GetItemAsStringAsync(string key) =>
		js.InvokeAsync<string?>("sessionStorage.getItem", key).AsTask();

	public Task<string?> KeyAsync(int index) => js.InvokeAsync<string?>("sessionStorage.key", index).AsTask();

	public async Task<bool> ContainsKeyAsync(string key) => await this.GetItemAsStringAsync(key) is not null;

	public Task<int> LengthAsync() => js.GetValueAsync<int>("sessionStorage.length").AsTask();

	public async Task<IEnumerable<string>> KeysAsync() =>
		await js.InvokeAsync<string[]>("Object.keys", await js.GetValueAsync<IJSObjectReference>("sessionStorage"));

	public Task RemoveItemAsync(string key) => js.InvokeVoidAsync("sessionStorage.removeItem", key).AsTask();

	public async Task RemoveItemsAsync(IEnumerable<string> keys) {
		foreach (var key in keys) {
			await this.RemoveItemAsync(key);
		}
	}

	public Task SetItemAsync<T>(string key, T data) =>
		this.SetItemAsStringAsync(key, JsonSerializer.Serialize(data));

	public Task SetItemAsync<T>(string key, T data, JsonTypeInfo<T> typeInfo) =>
		this.SetItemAsStringAsync(key, JsonSerializer.Serialize(data, typeInfo));

	public Task SetItemAsStringAsync(string key, string data) =>
		js.InvokeVoidAsync("sessionStorage.setItem", key, data).AsTask();

}
