using System.Text.Json.Serialization;
using Marten;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers().AddJsonOptions(
    options =>
    {
        // options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseUpper; // ImpactRadius -> IMPACT_RADIUS
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()); // No brainer.. Should be the default, imo. 
        //options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;  // a little weirder, but I like it.
    });

builder.Services.AddOpenApi();
builder.Services.AddSingleton<TimeProvider>(_ => TimeProvider.System);

builder.Services.AddMarten(opts =>
{
    var connectionString = builder.Configuration.GetConnectionString("vips") ??
                           throw new Exception("Missing connection string");
    opts.Connection(connectionString);
}).UseLightweightSessions();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.MapControllers();

app.Run();