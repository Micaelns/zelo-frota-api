using Application.Contracts.Abstractions.ContasService.Request;
using Application.Contracts.Abstractions.ContasService.Response;
using Application.DTO;

namespace Application.Contracts.Abstractions.ContasService;

public interface IAccountContasServiceClient
{
    public Task<Result<CreateAccountResponse>> CreateAsync(CreateAccountRequest createAccountRequest);
    public Task<Result<GetAccountResponse>> GetAsync(GetAccountRequest getAccountRequest);
    public Task<Result<GetAccountResponse>> GetOrDefaultAsync(GetAccountRequest getAccountRequest);
    public Task ChangeCodeAsync(ChangeAccountCodeRequest changeAccountCodeRequest);
}
