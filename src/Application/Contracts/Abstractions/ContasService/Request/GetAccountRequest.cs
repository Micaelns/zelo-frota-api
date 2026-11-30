namespace Application.Contracts.Abstractions.ContasService.Request;

public class GetAccountRequest
{
    public string AccountId { get; set; } = string.Empty;
    public string AccountCode { get; set; } = string.Empty;
}
