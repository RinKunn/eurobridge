using System.Text.Json.Serialization;
using EuroBridge.Gateway.Api.ExceptionHandling;
using EuroBridge.Gateway.Repository.Extensions;
using EuroBridge.Gateway.Service.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddApplicationServices()
    .AddExternalDependencies(builder.Configuration)
    .AddOutboxDispatcher(builder.Configuration)
    .AddGatewayRepositories(builder.Configuration);

builder.Services
    .AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GatewayExceptionHandler>();
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();
app.MapOpenApi();
app.MapHealthChecks("/health");
app.MapControllers();

await app.RunAsync();
