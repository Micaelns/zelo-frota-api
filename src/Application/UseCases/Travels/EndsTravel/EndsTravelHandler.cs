using Application.Contracts.Abstractions;
using Application.Contracts.Abstractions.ContasService;
using Application.Contracts.Abstractions.ContasService.Data;
using Application.Contracts.Abstractions.ContasService.Request;
using Application.Contracts.Abstractions.Travels.Query;
using Application.Contracts.Events;
using Application.DTO;
using Application.DTO.Travel;
using Application.Mappers;
using Domain.Entities;
using Domain.Interfaces.Repository;
using MediatR;
using Microsoft.Extensions.Logging;
using System.Globalization;

namespace Application.UseCases.Travels.EndsTravel;

public class EndsTravelHandler(IVehicleRepository repository, ITravelQuery travelQuery, IMessageProducer producer, IAccountContasServiceClient accountContasServiceClient, IFinancialEntriesServiceClient financialEntriesServiceClient, ILogger<EndsTravelHandler> logger) : IRequestHandler<EndsTravelCommand, Result<TravelDTO>>
{
    private readonly IVehicleRepository _repository = repository;
    private readonly ITravelQuery _travelQuery = travelQuery;
    private readonly IMessageProducer _producer = producer;
    private readonly ILogger<EndsTravelHandler> _logger = logger;
    private readonly IAccountContasServiceClient _accountContasServiceClient = accountContasServiceClient;
    private readonly IFinancialEntriesServiceClient _financialEntriesServiceClient = financialEntriesServiceClient;

    public async Task<Result<TravelDTO>> Handle(
        EndsTravelCommand command,
        CancellationToken cancellationToken)
    {
        try
        {
            var vehicle = await _repository.FindAsync(command.VehicleId);

            if (vehicle is null)
            {
                _logger.LogError("Veículo {@VehicleId} não encontrado", command.VehicleId);
                return Result<TravelDTO>.Failure("Veículo não encontrado");
            }

            var travel = await _travelQuery.GetOpenTravelInVehicleAsync(command.VehicleId);

            if (travel is null)
            {
                _logger.LogError("Não existe viagem em andamento para {@VehicleId} ", command.VehicleId);
                return Result<TravelDTO>.Failure("Não existe viagem em andamento");
            }

            vehicle.EndTravel(travel, command.FinishMileage, command.FuelQTD, command.WhenArrived);

            await SendFinancialEntries(vehicle.Plate, command);

            await _repository.SaveChangesAsync();
            await Notify(travel, command, cancellationToken);

            _logger.LogInformation("Viagem do veículo {@Plate} foi finalizado com sucesso.", vehicle.Plate);
            return Result<TravelDTO>.Success(TravelMapper.ToTravelDTO(travel));
        }
        catch (Exception ex)
        {
            _logger.LogError("Erro no processo de finalizar viagem. {@command} {@error}", command, ex.Message);
            return Result<TravelDTO>.Failure(ex.Message);
        }
    }

    private async Task Notify(Travel travel, EndsTravelCommand command, CancellationToken cancellationToken)
    {
        await _producer.PublishAsync(new TravelEndedEvent()
        {
            TravelId = travel.Id,
            VehicleId = travel.VehicleId,
            DestinationId = travel.DestinationId,
            StartedMileage = travel.StartedMileage,
            FinishedMileage = travel.FinishedMileage,
            Autonomy = travel.Autonomy,
            Start = travel.Start,
            End = travel.End
        }, cancellationToken);

    }

    private async Task SendFinancialEntries(string plate, EndsTravelCommand command)
    {
        if (command.FuelValue > 0 && command.FuelQTD > 0)
        {
            var valuePay = ((command.FuelValue ?? 0m) * (decimal)command.FuelQTD)
                            .ToString("F2", CultureInfo.InvariantCulture);

            var elementsInput = new List<InstallmentInput>()
                {
                    new()
                    {
                        Value = valuePay,
                        DueDate = DateOnly.FromDateTime(DateTime.UtcNow)
                    }
                };
            var account = await _accountContasServiceClient.GetOrDefaultAsync(new GetAccountRequest { AccountCode = plate });

            if (!account.IsSuccess)
            {
                _logger.LogError("Erro no acesso da conta do veiculo {@plate}. {@error}", plate, account.Error);
                return;
            }

            var prepareRequest = new CreateFinancialEntryRequest
            {
                AccountId = account?.Value?.AccountId,
                Value = valuePay,
                Type = Contracts.Abstractions.ContasService.Enum.FinancialEntryType.Expense,
                Description = "Despesa com combustivel na garagem",
                ShortDescription = "Despesa com combustivel",
                ManualInstallments = new(elementsInput)
            };

            var financialEntries = await _financialEntriesServiceClient.CreateAsync(
                prepareRequest);

            if (!financialEntries.IsSuccess)
            {
                _logger.LogError("Erro ao integrar dados com a Conta {@conta}. {@Error}", plate, financialEntries.Error);
            }
        }

    }
}
