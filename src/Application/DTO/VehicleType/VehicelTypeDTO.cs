namespace Application.DTO.VehicleType;

public class VehicleTypeDTO
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string RequeridLicenseCategory { get; set; } = string.Empty;
}
