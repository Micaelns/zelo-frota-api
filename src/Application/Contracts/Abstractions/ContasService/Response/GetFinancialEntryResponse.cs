using Application.Contracts.Abstractions.ContasService.Data;
using Application.Contracts.Abstractions.ContasService.Enum;

namespace Application.Contracts.Abstractions.ContasService.Response;

public class GetFinancialEntryResponse
{
    public string FinancialEntryId { get; set; } = string.Empty;
    public string AccountId { get; set; } = string.Empty;
    public string ShortDescription { get; set; } = string.Empty;
    public string? Description { get; set; } 
    public string Value { get; set; } = string.Empty;
    public FinancialEntryType FinancialEntryType { get; set; }
    public FinancialEntryStatus FinancialEntryStatus { get; set; }
    public string? CounterpartyId { get; set; } 
    public int CreatedByUserId { get; set; }
    public string SourceSystem { get; set; } = "zelo-frota-api";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public List<Installment> Installment { get; set; } = [];
}