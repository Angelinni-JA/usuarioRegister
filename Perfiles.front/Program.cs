using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Perfiles.front;
using Perfiles.front.Services;
using Blazored.LocalStorage;
using Microsoft.Extensions.Configuration;
using System;
using System.Net.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Components.Authorization;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

// Configure root components
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Configure HTTP client with error handling
builder.Services.AddScoped(sp => 
{
    var config = sp.GetRequiredService<IConfiguration>();
    var baseAddress = config["ApiBaseUrl"] ?? builder.HostEnvironment.BaseAddress;
    
    return new HttpClient 
    { 
        BaseAddress = new Uri(baseAddress),
        Timeout = TimeSpan.FromSeconds(30)
    };
});

// Add authentication
builder.Services.AddOptions();
builder.Services.AddAuthorizationCore();
builder.Services.AddScoped<AuthenticationStateProvider, AuthStateProvider>();

// Add services
builder.Services.AddBlazoredLocalStorage();

// Register services with proper lifetime management
builder.Services.AddScoped<AuthStateProvider>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<CamiloAngelService>();
builder.Services.AddScoped<ComentarioService>();

// Configure HttpClient
builder.Services.AddScoped(sp => 
{
    var client = new HttpClient 
    { 
        BaseAddress = new Uri(builder.HostEnvironment.BaseAddress),
        Timeout = TimeSpan.FromSeconds(30)
    };
    return client;
});

// Add logging
builder.Logging.SetMinimumLevel(LogLevel.Warning);

// Build and run the application
var host = builder.Build();

// Initialize any required services
var authService = host.Services.GetRequiredService<AuthService>();
await authService.InitializeAsync();

await host.RunAsync();
