using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using StudentAnalyzer.Client;
using StudentAnalyzer.Client.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("http://localhost:5257/") });
builder.Services.AddScoped<AuthState>();
builder.Services.AddScoped<ToastService>();
builder.Services.AddScoped<StudentApiClient>();

await builder.Build().RunAsync();
