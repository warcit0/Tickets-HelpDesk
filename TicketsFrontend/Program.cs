using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using TicketsFrontend;
using TicketsFrontend.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("http://localhost:5197/") });
builder.Services.AddScoped<TicketService>();
builder.Services.AddScoped<ComentarioService>();
builder.Services.AddScoped<CategoriaTicketService>();

await builder.Build().RunAsync();
