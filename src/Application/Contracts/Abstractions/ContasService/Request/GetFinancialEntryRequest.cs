namespace Application.Contracts.Abstractions.ContasService.Request;

public class GetFinancialEntryRequest
{
    public string AccountId { get; set; } = string.Empty;
    public string FinancialEntryId { get; set; } = string.Empty;
}
