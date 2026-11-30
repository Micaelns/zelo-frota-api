using Application.Contracts.Abstractions;
using Application.Contracts.Abstractions.ContasService;
using Application.Contracts.Abstractions.Travels.Query;
using Application.Contracts.Abstractions.Vehicles.Query;
using Application.Contracts.Abstractions.VehicleTypes;
using Application.Security;
using Contas.Api.V1;
using Domain.Interfaces.Repository;
using Infra.Data.Queries;
using Infra.Data.Repositories;
using Infra.External.ContasService;
using Infra.External.ContasService.Interseptors;
using Infra.Messaging.Kafka;
using Infra.Messaging.Kafka.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Infra.Extensions;

public static class ImplementsExtensions
{
    public static IServiceCollection ImplementsRepository(this IServiceCollection services)
    {
        services.AddScoped<IVehicleRepository, VehicleRepository>();
        services.AddScoped<IVehicleTypeRepository, VehicleTypeRepository>();
        services.AddScoped<IDestinationRepository, DestinationRepository>();
        services.AddScoped<IDriverRepository, DriverRepository>();
        services.AddScoped<ITravelQuery, TravelQuery>();
        services.AddScoped<IVehicleQuery, VehicleQuery>();
        services.AddScoped<IVehicleTypeQuery, VehicleTypeQuery>();

        return services;
    }

    public static IServiceCollection ImplementsServices(this IServiceCollection services)
    {
        services.AddSingleton<IMessageProducer, KafkaProducer>();
        services.AddSingleton<IEventTopicMapper, EventTopicMapper>();
        services.AddSingleton<IPermissionAuthorization, PermissionAuthorization>();
        services.RegisterGRPC();

        return services;
    }

    private static IServiceCollection RegisterGRPC(this IServiceCollection services)
    {
        services.AddTransient<GrpcAuthInterceptor>();

        services.AddGrpcClient<AccountsService.AccountsServiceClient>((serviceProvider, options) =>
        {
            var grpcSettings = serviceProvider.GetRequiredService<IOptions<GrpcSettings>>().Value;
            options.Address = new Uri(grpcSettings.URL);
        })
        .AddInterceptor<GrpcAuthInterceptor>();

        services.AddGrpcClient<FinancialEntriesService.FinancialEntriesServiceClient>((serviceProvider, options) =>
        {
            var grpcSettings = serviceProvider.GetRequiredService<IOptions<GrpcSettings>>().Value;
            options.Address = new Uri(grpcSettings.URL);
        })
        .AddInterceptor<GrpcAuthInterceptor>();

        services.AddSingleton<IAccountContasServiceClient, AccountServiceClient>();
        services.AddSingleton<IFinancialEntriesServiceClient, FinancialEntriesServiceClient>();
        
        return services;
    }
}
