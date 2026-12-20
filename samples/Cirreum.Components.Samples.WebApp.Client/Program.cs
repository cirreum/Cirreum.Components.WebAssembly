using Cirreum.Components.Samples;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.Services.AddSampleServices();

var host = builder.Build();
await host.Services.LoadScriptsAsync();
await host.RunAsync();
