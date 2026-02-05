using WorkerTemplate.Core.BackgroundServices;
using WorkerTemplate.Core.Services;
using WorkerTemplate.Infrastructure.Persistence;
using WorkerTemplate.Infrastructure.Services;

#if DEBUG
Environment.SetEnvironmentVariable("DOTNET_ENVIRONMENT", "Development");
#endif

HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);
/*
builder.AddSerilogLogging("TecDocService.Worker", options =>
{
	options.WithOverride("System.Net.Http.HttpClient", Serilog.Events.LogEventLevel.Warning);
});
*/
builder.Services.AddLogging();

{
	builder.AddPersistence();
	builder.AddInfrastructureServices();
	builder.AddServices();

	builder.AddBackgroundServices();
}

IHost host = builder.Build();
await host.RunAsync();
