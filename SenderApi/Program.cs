using MessageContracts;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Wolverine;
using Wolverine.AzureServiceBus;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddOpenApiDocument();

builder.Services.AddWolverine(options =>
{
    options.UseAzureServiceBus(ConnectionStrings.AzureServiceBus)
        .AddTenantByConnectionString("test", ConnectionStrings.TestAzureServiceBus)
        .AutoProvision()
        .UseConventionalRouting();
});

var app = builder.Build();

// Configure the HTTP request pipeline.

if (app.Environment.IsDevelopment())
{
    app.UseOpenApi();
    app.UseSwaggerUi();
}
else
    app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
