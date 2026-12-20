namespace Cirreum.Components;

using Microsoft.AspNetCore.Components;
using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

public static class EventUtil {

	public static Action AsNonRenderingEventHandler(Action callback)
		=> new SyncReceiver(callback).Invoke;

	public static Action<TValue> AsNonRenderingEventHandler<TValue>(Action<TValue> callback)
		=> new SyncReceiver<TValue>(callback).Invoke;

	public static Func<Task> AsNonRenderingEventHandler(Func<Task> callback)
		=> new AsyncReceiver(callback).Invoke;

	public static Func<TValue, Task> AsNonRenderingEventHandler<TValue>(Func<TValue, Task> callback)
		=> new AsyncReceiver<TValue>(callback).Invoke;


	private record SyncReceiver(Action Callback) : ReceiverBase(Callback.Target) {
		public void Invoke() => this.Callback();
	}

	private record SyncReceiver<T>(Action<T> Callback) : ReceiverBase(Callback.Target) {
		public void Invoke(T arg) => this.Callback(arg);
	}

	private record AsyncReceiver(Func<Task> Callback) : ReceiverBase(Callback.Target) {
		public Task Invoke() => this.Callback();
	}

	private record AsyncReceiver<T>(Func<T, Task> Callback) : ReceiverBase(Callback.Target) {
		public Task Invoke(T arg) => this.Callback(arg);
	}

	private record ReceiverBase(object? Owner) : IHandleEvent {

		public async Task HandleEventAsync(EventCallbackWorkItem item, object? arg) {
			try {
				await item.InvokeAsync(arg);
			} catch (Exception ex) when (ex is not OperationCanceledException && this.Owner is ComponentBase) {
				// Blazor takes this object for the owner of the event, and it has no place in the page. The error is
				// reported for the component, so that it reaches the error boundary around it.
				await DispatchExceptionAsync((ComponentBase)this.Owner, ex);
			}
		}

	}

	[UnsafeAccessor(UnsafeAccessorKind.Method, Name = "DispatchExceptionAsync")]
	private static extern Task DispatchExceptionAsync(ComponentBase component, Exception exception);

}
