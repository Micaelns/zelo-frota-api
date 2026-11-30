namespace Application.Contracts.Abstractions.ContasService.Request;

public class ChangeAccountCodeRequest
{
    public string AccountId {  get; set; } = string.Empty;
    public string NewCode { get; set; } = string.Empty;
}
