using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

using pbl3_front;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped<pbl3_front.Services.PersonService>();
builder.Services.AddScoped<pbl3_front.Services.ViolationService>();
builder.Services.AddScoped<pbl3_front.Services.TypeService>();
builder.Services.AddScoped<pbl3_front.Services.BrandService>();
builder.Services.AddScoped<pbl3_front.Services.ReportService>();
builder.Services.AddScoped<pbl3_front.Services.ReportInfoService>();
builder.Services.AddScoped<pbl3_front.Services.VehicleService>();
builder.Services.AddScoped<pbl3_front.Services.PoliceService>();
builder.Services.AddScoped<pbl3_front.Services.ToastService>();
builder.Services.AddScoped<pbl3_front.Services.StatisticsService>();

builder.Services.AddScoped(sp => {
    var httpClient = new HttpClient {
        BaseAddress = new Uri("http://localhost:5081")
    };
    return httpClient;
});

await builder.Build().RunAsync();

