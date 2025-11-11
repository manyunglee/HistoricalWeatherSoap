using SoapCore;
using HistoricalWeatherSoap.Services;
using Microsoft.AspNetCore.Builder;   

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSoapCore();
builder.Services.AddSingleton<IWeatherHistoryService, WeatherHistoryService>();

var app = builder.Build();

// Serve wwwroot/index.html at "/"
app.UseDefaultFiles();
app.UseStaticFiles();

// Minimal routing
app.MapControllers();


((IApplicationBuilder)app).UseSoapEndpoint<IWeatherHistoryService>(
    "/WeatherHistory.svc",
    new SoapEncoderOptions(),
    SoapSerializer.XmlSerializer);

app.Run();




