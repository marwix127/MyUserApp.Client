using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MyApp.Client;
using MyApp.Client.services;
using Blazored.LocalStorage;
using Microsoft.Extensions.DependencyInjection;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Registrar el Interceptor
builder.Services.AddTransient<AuthHttpMessageHandler>();

// Configurar HttpClient con el Interceptor
builder.Services.AddHttpClient("MyAPI", client => 
{
    client.BaseAddress = new Uri("http://localhost:5216/");
})
.AddHttpMessageHandler<AuthHttpMessageHandler>();

// Registrar el HttpClient por defecto para que inyecte el configurado arriba
builder.Services.AddScoped(sp => sp.GetRequiredService<IHttpClientFactory>().CreateClient("MyAPI"));

builder.Services.AddScoped<UserService>();
builder.Services.AddBlazoredLocalStorage();

await builder.Build().RunAsync();
