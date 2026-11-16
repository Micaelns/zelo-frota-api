using Application.DTO.VehicleType;

namespace Application.Contracts.Abstractions.VehicleTypes;

public interface IVehicleTypeQuery
{
    public Task<(IEnumerable<VehicleTypeDTO>, int totalItems)> AllAsync(int page, int take);
}
