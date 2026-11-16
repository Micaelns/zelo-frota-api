using Application.DTO;
using Application.DTO.VehicleType;
using MediatR;

namespace Application.UseCases.VehicleTypes.ListVehicleType;

public class ListVehicleTypeQuery : IRequest<Result<List<VehicleTypeDTO>>>
{
    public int Page { get; set; } = 1;
    public int Take { get; set; } = 10;
}
