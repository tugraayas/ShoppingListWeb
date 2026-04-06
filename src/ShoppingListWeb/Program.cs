using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using ShoppingListWeb;
using ShoppingListWeb.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// API'ye istek atmak için HttpClient — API'nin adresi burada
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri("https://localhost:61148/")
});

builder.Services.AddScoped<ShoppingApiService>();

await builder.Build().RunAsync();
