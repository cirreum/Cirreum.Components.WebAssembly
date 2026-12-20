using Cirreum.Components.Samples;
using Cirreum.Components.Samples.WebApp;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorComponents()
	.AddInteractiveWebAssemblyComponents();
builder.Services.AddSampleServices();

var app = builder.Build();
app.UseHttpsRedirection();
app.UseAntiforgery();
app.MapStaticAssets();
app.MapRazorComponents<App>()
	.AddInteractiveWebAssemblyRenderMode()
	.AddAdditionalAssemblies(typeof(Routes).Assembly);

app.Run();
