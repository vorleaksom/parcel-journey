using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using ParcelJourney.Web;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.Services.AddScoped<SoundPlayer>();
builder.Services.AddScoped<PageScroller>();
builder.Services.AddScoped<ProgressStore>();
builder.Services.AddScoped<AchievementFeed>();
builder.Services.AddScoped<CaseDatabase>();

await builder.Build().RunAsync();
