using Application.Contracts.Abstractions.ContasService.Data;
using Application.Contracts.Abstractions.ContasService.Enum;

namespace Application.Contracts.Abstractions.ContasService.Request;

public class CreateFinancialEntryRequest
{
    public string AccountId { get; set; } = string.Empty;
    public string ShortDescription { get; set; } = string.Empty;
    public string? Description { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public FinancialEntryType Type { get; set; }
    public ManualInstallments? ManualInstallments { get; set; }
    public GeneratedInstallments? GeneratedInstallments { get; set; }
    public string? CounterPartyId { get; set; }
    public string SourceSystem { get; set; } = "zelo-frota-api";

}