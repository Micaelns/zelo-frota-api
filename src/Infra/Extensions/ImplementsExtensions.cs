using Application.Contracts.Abstractions;
using Application.Contracts.Abstractions.Travels.Query;
using Application.Contracts.Abstractions.Vehicles.Query;
using Application.Contracts.Abstractions.VehicleTypes;
using Application.Security;
using Domain.Interfaces.Repository;
using Infra.Data.Queries;
using Infra.Data.Repositories;
using Infra.Messaging.Kafka;
using Infra.Messaging.Kafka.Interfaces;
using Microsoft.Extensions.DependencyInjection;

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

        return services;
    }
}
