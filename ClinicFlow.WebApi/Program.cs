
using ClinicFlow.Infrastructure.RealTime;
using ClinicFlow.Infrastructure.Data;

using Scalar.AspNetCore;
using Serilog;
using Serilog.Events;

var builder = WebApplication.CreateBuilder(args);

// use serilog
builder.Host.UseSerilog((context, config) =>
    config.ReadFrom.Configuration(context.Configuration));

builder.Services
    .AddPresentation(builder.Configuration)
    .AddApplication()
    .AddInfrastructure(builder.Configuration);


var app = builder.Build();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "ClinicFlow API V1");

        options.EnableDeepLinking();
        options.DisplayRequestDuration();
        options.EnableFilter();
    });

    app.MapScalarApiReference();

    await app.InitialiseDatabaseAsync();

}
else
{
    app.UseHsts();
}


app.UseCoreMiddlewares(builder.Configuration);


app.MapControllers().RequireRateLimiting("SlidingWindow");

app.MapHub<AppointmentHub>(AppointmentHub.Url);

app.Run();
