namespace Cirreum.Components.Tests;

using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;

public sealed class RecordingLoggerProvider : ILoggerProvider, ILogger {

	public ConcurrentQueue<string> Errors { get; } = [];

	public ILogger CreateLogger(string categoryName) => this;

	public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

	public bool IsEnabled(LogLevel logLevel) => true;

	public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter) {
		if (logLevel >= LogLevel.Error) {
			this.Errors.Enqueue(formatter(state, exception));
		}
	}

	public void Dispose() { }

}
