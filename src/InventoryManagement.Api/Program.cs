using InventoryManagement.Api.Common.Extensions;
using InventoryManagement.Api.Common.Persistence;
using Serilog;

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog((ctx, cfg) =>
    cfg.ReadFrom.Configuration(ctx.Configuration)
       .Enrich.WithMachineName()
       .Enrich.WithThreadId()
       .WriteTo.Console()
       .WriteTo.File("logs/inventory-.log", rollingInterval: RollingInterval.Day));
builder.Services.AddApiServices(builder.Configuration);
var app = builder.Build();
app.UseApiPipeline();
await DbSeeder.SeedAsync(app.Services);
app.Run();
