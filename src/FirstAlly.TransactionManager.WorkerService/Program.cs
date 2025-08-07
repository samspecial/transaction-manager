using Microsoft.AspNetCore.Builder;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog(
    (HostBuilderContext context, IServiceProvider serviceProvider, LoggerConfiguration config) => config.ReadFrom
        .Configuration(context.Configuration)
        .ReadFrom.Services(serviceProvider));

builder.Services.Configure<HostOptions>(x =>
  {
      x.ServicesStartConcurrently = true;
      x.ServicesStopConcurrently = false;

  });

builder.Services.AddHostedService<SampleWorker>();
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddWorkerServices();



var app = builder.Build();


app.UseSerilogRequestLogging();

app.Run();
