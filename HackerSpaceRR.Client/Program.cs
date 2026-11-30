using Common.Interfaces;
using HackerSpaceRR.Client.DALs;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.Services.AddScoped(_ => new HttpClient
{
    BaseAddress = new Uri(builder.HostEnvironment.BaseAddress)
});
builder.Services.AddScoped<IBadgeEditDAL, BadgeEditClientDAL>();
builder.Services.AddScoped<IBadgeListDAL, BadgeListClientDAL>();
builder.Services.AddScoped<IBadgeViewDAL, BadgeViewClientDAL>();

builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddAuthenticationStateDeserialization();

await builder.Build().RunAsync();
