using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

using pbl3_front;
using pbl3_front.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped<PersonService>();
builder.Services.AddScoped<ViolationService>();
builder.Services.AddScoped<TypeService>();
builder.Services.AddScoped<ReportService>();
builder.Services.AddScoped<BrandService>();
builder.Services.AddScoped<VehicleService>();
builder.Services.AddScoped<HomeService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<PoliceService>();
builder.Services.AddScoped<StatisticsService>();

builder.Services.AddScoped(sp => new HttpClient {
    BaseAddress = new Uri("http://localhost:5081")
});

await builder.Build().RunAsync();

