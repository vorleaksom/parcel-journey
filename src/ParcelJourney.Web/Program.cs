using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using ParcelJourney.Web;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.Services.AddScoped<SoundPlayer>();
builder.Services.AddScoped<ProgressStore>();

await builder.Build().RunAsync();
