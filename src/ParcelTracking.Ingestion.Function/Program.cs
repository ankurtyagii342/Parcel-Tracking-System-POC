using Microsoft.Extensions.Hosting;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.DependencyInjection;
using ParcelTracking.Domain.Interfaces;
using ParcelTracking.Infrastructure.Repositories;

var host = new HostBuilder()
    .ConfigureFunctionsWorkerDefaults()
    .ConfigureServices(services =>
    {
        services.AddSingleton<IParcelRepository, InMemoryParcelRepository>();
    })
    .Build();

host.Run();