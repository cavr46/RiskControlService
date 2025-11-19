using RiskControlService.Application;
using RiskControlService.Infrastructure;
using RiskControlService.Worker.Workers;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureServices((context, services) =>
    {
        services.AddApplication();
        services.AddInfrastructure(context.Configuration);

        services.AddHostedService<RiskEvaluationRequestWorker>();
    })
    .Build();

await host.RunAsync();await host.RunAsync();