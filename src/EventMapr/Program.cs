using System.Text.Json;
using EventMapr.Configuration;
using EventMapr.Hubs;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// Layer an extra JSON file over appsettings.json when the process is given one
// (the Docker run command mounts a config and sets EVENTMAPR_CONFIG_PATH).
var configurationFile = Environment.GetEnvironmentVariable("EVENTMAPR_CONFIG_PATH");
if (!string.IsNullOrWhiteSpace(configurationFile))
{
    builder.Configuration.AddJsonFile(configurationFile, optional: false, reloadOnChange: true);
}

builder.WebHost.UseUrls("http://0.0.0.0:5000");

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        // Settings.Map and Settings.Types are dictionaries. The map page reads
        // camel-cased keys (apiKey, lineDuration, event1), which Newtonsoft did
        // by default and System.Text.Json does not.
        options.JsonSerializerOptions.DictionaryKeyPolicy = JsonNamingPolicy.CamelCase;
    });

builder.Services.AddSignalR()
    .AddJsonProtocol(options =>
    {
        options.PayloadSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    });

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "EventMapr", Version = "v1" });
});

builder.Services.Configure<Settings>(builder.Configuration.GetSection("Settings"));

var app = builder.Build();

app.UseFileServer();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "EventMapr V1");
});

app.MapHub<MapHub>("/mapHub");
app.MapControllers();

app.Run();
