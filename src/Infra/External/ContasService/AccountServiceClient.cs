using Application.Contracts.Abstractions.ContasService;
using Application.DTO;
using Contas.Api.V1;
using Grpc.Core;
using Microsoft.Extensions.Logging;
using ContasRequest = Application.Contracts.Abstractions.ContasService.Request;
using ContasResponse = Application.Contracts.Abstractions.ContasService.Response;

namespace Infra.External.ContasService;

public class AccountServiceClient(AccountsService.AccountsServiceClient grpcClient, ILogger<AccountServiceClient> logger) : IAccountContasServiceClient
{
    private readonly AccountsService.AccountsServiceClient _grpcClient = grpcClient;
    private readonly ILogger<AccountServiceClient> _logger = logger;

    public async Task ChangeCodeAsync(ContasRequest.ChangeAccountCodeRequest changeAccountCodeRequest)
    {
        try
        {
            await _grpcClient.ChangeAccountCodeAsync(
                new Contas.Api.V1.ChangeAccountCodeRequest { AccountId = changeAccountCodeRequest.AccountId });
        }
        catch (RpcException ex)
        {
            var errorResponse = $"{ex.StatusCode} : {ex.Status.Detail}";
            _logger.LogError("Error ChangeAccountCodeAsync. {@errorResponse} ", errorResponse);
        }
        catch (Exception ex)
        {
            _logger.LogError("Internal Error ChangeAccountCodeAsync. {@error} ", ex.Message);
        }
    }

    public async Task<Result<ContasResponse.CreateAccountResponse>> CreateAsync(ContasRequest.CreateAccountRequest createAccountRequest)
    {
        try
        {
            var newAccounts = await _grpcClient.CreateAccountAsync(
                new Contas.Api.V1.CreateAccountRequest { Code = createAccountRequest.Code });

            return Result<ContasResponse.CreateAccountResponse>.Success(new ContasResponse.CreateAccountResponse { AccountId = newAccounts.AccountId });
        }
        catch (RpcException ex)
        {
            var errorType = ex.StatusCode == StatusCode.Unauthenticated ? ErrorType.AccessUnauthorized : ErrorType.Internal;
            var errorResponse = $"{ex.StatusCode} : {ex.Status.Detail}";
            _logger.LogError("Error CreateAsync. {@errorResponse} ", errorResponse);
            return Result<ContasResponse.CreateAccountResponse>.Failure(errorResponse, errorType);
        }
        catch (Exception ex)
        {
            _logger.LogError("Internal Error ChangeAccountCodeAsync. {@error} ", ex.Message);
            return Result<ContasResponse.CreateAccountResponse>.Failure("Internal Error!", ErrorType.Internal);
        }
    }

    public async Task<Result<ContasResponse.GetAccountResponse>> GetAsync(ContasRequest.GetAccountRequest getAccountRequest)
    {
        try
        {
            var newAccounts = await _grpcClient.GetAccountAsync(new Contas.Api.V1.GetAccountRequest() { AccountId = getAccountRequest.AccountId, AccountCode = getAccountRequest.AccountCode });
            return Result<ContasResponse.GetAccountResponse>.Success(new ContasResponse.GetAccountResponse
            {
                AccountId = newAccounts.AccountId,
                Code = newAccounts.Code,
                CreatedAt = newAccounts.CreatedAt.ToDateTime()
            });
        }
        catch (RpcException ex)
        {
            _logger.LogError("Error GetAccountAsync. {@StatusCode}: {@Detail} ", ex.StatusCode, ex.Status.Detail);
            return Result<ContasResponse.GetAccountResponse>.Failure(ex.StatusCode + ":" + ex.Status.Detail, ex.StatusCode == StatusCode.NotFound ? ErrorType.NotFound: ErrorType.Internal);
        }
    }

    public async Task<Result<ContasResponse.GetAccountResponse>> GetOrDefaultAsync(ContasRequest.GetAccountRequest getAccountRequest)
    {
        var account = await GetAsync(getAccountRequest);
        if (!account.IsSuccess)
        {
            if ( account.ErrorType != ErrorType.NotFound)
            {
                return account;
            }
        }

        var newAccount = await CreateAsync( new ContasRequest.CreateAccountRequest
        {
            Code = getAccountRequest.AccountCode
        });

        if (!newAccount.IsSuccess)
        {
            return Result<ContasResponse.GetAccountResponse>.Failure(newAccount.Error, newAccount.ErrorType);
        }

        return Result<ContasResponse.GetAccountResponse>.Success(new ContasResponse.GetAccountResponse { 
            AccountId = newAccount.Value?.AccountId, 
            Code = getAccountRequest.AccountCode 
        });
    }
}
