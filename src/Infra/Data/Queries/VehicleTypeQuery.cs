using Application.Contracts.Abstractions.VehicleTypes;
using Application.DTO.VehicleType;
using Infra.Data.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Infra.Data.Queries;

public class VehicleTypeQuery(ZeloFrotaDbContext context) : IVehicleTypeQuery
{
    private readonly ZeloFrotaDbContext _context = context;
    public async Task<(IEnumerable<VehicleTypeDTO>, int totalItems)> AllAsync(int page, int take = 10)
    {
        var skip = (page - 1) * take;
        var query = _context.VehicleTypes.AsNoTracking();

        int totalItems = await query.CountAsync();

        var items = await query
                    .OrderByDescending(element => element.Name)
                    .Select(element => new VehicleTypeDTO
                    {
                        Id = element.Id,
                        Name = element.Name,
                        RequeridLicenseCategory = element.RequeridLicenseCategory.ToString()
                    })
                    .Skip(skip)
                    .Take(take)
                    .ToListAsync();

        return (items, totalItems);
    }
}
