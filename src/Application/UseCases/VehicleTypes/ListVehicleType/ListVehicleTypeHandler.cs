using Application.Contracts.Abstractions.VehicleTypes;
using Application.DTO;
using Application.DTO.VehicleType;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.VehicleTypes.ListVehicleType;

public class ListVehicleTypeHandler(IVehicleTypeQuery repository, ILogger<ListVehicleTypeHandler> logger) : IRequestHandler<ListVehicleTypeQuery, Result<List<VehicleTypeDTO>>>
{
    private readonly IVehicleTypeQuery _repository = repository;
    private readonly ILogger<ListVehicleTypeHandler> _logger = logger;

    public async Task<Result<List<VehicleTypeDTO>>> Handle(
        ListVehicleTypeQuery query,
        CancellationToken cancellationToken)
    {
        try
        {
            var pagination = new Pagination(query.Page, query.Take);
            var (vehicleTypeList, totalItems) = await _repository.AllAsync(pagination.CurrentPage, pagination.PerPage);
            pagination.TotalItems = totalItems;

            _logger.LogInformation("Listagem de tipos de veículo com sucesso.");
            return Result<List<VehicleTypeDTO>>.Success(vehicleTypeList.ToList(), pagination);
        }
        catch (Exception ex)
        {
            _logger.LogError("Erro no processo de listar tipos de veiculo. {@query} {@error}", query, ex.Message);
            return Result<List<VehicleTypeDTO>>.Failure(ex.Message, ErrorType.Internal);
        }
    }
}
