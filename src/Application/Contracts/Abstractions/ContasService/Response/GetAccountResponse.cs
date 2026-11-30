namespace Application.Contracts.Abstractions.ContasService.Response;

public class GetAccountResponse
{
    public string AccountId { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
