using Application.Contracts.Abstractions.ContasService;
using Application.DTO;
using Contas.Api.V1;
using Grpc.Core;
using Microsoft.Extensions.Logging;
using ContasData = Application.Contracts.Abstractions.ContasService.Data;
using ContasRequest = Application.Contracts.Abstractions.ContasService.Request;
using ContasResponse = Application.Contracts.Abstractions.ContasService.Response;


namespace Infra.External.ContasService;

public class FinancialEntriesServiceClient(FinancialEntriesService.FinancialEntriesServiceClient grpcClient, ILogger<FinancialEntriesServiceClient> logger) : IFinancialEntriesServiceClient
{
    private readonly FinancialEntriesService.FinancialEntriesServiceClient _grpcClient = grpcClient;
    private readonly ILogger<FinancialEntriesServiceClient> _logger = logger;

    public async Task<Result<ContasResponse.CreateFinancialEntryResponse>> CreateAsync(ContasRequest.CreateFinancialEntryRequest request)
    {
        try
        {
            var tmpRequest = new Contas.Api.V1.CreateFinancialEntryRequest
            {
                AccountId = request.AccountId,
                ShortDescription = request.ShortDescription,
                Description = request.Description,
                Type = (Contas.Api.V1.FinancialEntryType)(int)request.Type,
                Value = request.Value,
                SourceSystem = request.SourceSystem
            };
            var manualInstallments = ConvertManualInstallments(request.ManualInstallments);
            var generatedInstallments = ConvertGeneratedInstallments(request.GeneratedInstallments);

            if (manualInstallments is not null)
            {
                tmpRequest.ManualInstallments = manualInstallments;
            }

            if (generatedInstallments is not null)
            {
                tmpRequest.GeneratedInstallments = ConvertGeneratedInstallments(request.GeneratedInstallments);
            }

            if (request?.CounterPartyId is not null)
            {
                tmpRequest.CounterpartyId = request?.CounterPartyId;
            }

            var installmentPlan = tmpRequest.InstallmentPlanCase;
             
            var newAccounts = await _grpcClient.CreateFinancialEntryAsync(
                tmpRequest);

            return Result<ContasResponse.CreateFinancialEntryResponse>.Success(new ContasResponse.CreateFinancialEntryResponse { FinancialEntryId = newAccounts.FinancialEntryId });
        }
        catch (RpcException ex)
        {
            var errorType = ex.StatusCode == StatusCode.Unauthenticated ? ErrorType.AccessUnauthorized : ErrorType.Internal;
            var errorResponse = $"{ex.StatusCode} : {ex.Status.Detail}";
            _logger.LogError("Error CreateAsync. {@errorResponse} ", errorResponse);
            return Result<ContasResponse.CreateFinancialEntryResponse>.Failure(errorResponse, errorType);
        }
        catch (Exception ex)
        {
            _logger.LogError("Internal Error ChangeAccountCodeAsync. {@error} ", ex.Message);
            return Result<ContasResponse.CreateFinancialEntryResponse>.Failure("Internal Error!", ErrorType.Internal);
        }
    }


    public Task<Result<ContasResponse.CreateFinancialEntryResponse>> GetFinancialEntry(ContasRequest.GetFinancialEntryRequest getFinancialEntryRequest)
    {
        throw new NotImplementedException();
    }

    private static Contas.Api.V1.ManualInstallments? ConvertManualInstallments(ContasData.ManualInstallments? manualInstallments)
    {
        if (manualInstallments is null)
        {
            return null;
        }

        return new Contas.Api.V1.ManualInstallments
        {
            Installments =
            {
                manualInstallments.Installments.Select(item => new Contas.Api.V1.InstallmentInput
                {
                    Value = item.Value,
                    DueDate = new Contas.Api.V1.LocalDate
                    {
                        Year = item.DueDate.Year,
                        Month = item.DueDate.Month,
                        Day = item.DueDate.Day
                    },
                    SchedulingDate = item.SchedulingDate.HasValue
                        ? new Contas.Api.V1.LocalDate
                        {
                            Year = item.SchedulingDate.Value.Year,
                            Month = item.SchedulingDate.Value.Month,
                            Day = item.SchedulingDate.Value.Day
                        }
                        : null
                })
            }
        };
    }

    private static Contas.Api.V1.GeneratedInstallments? ConvertGeneratedInstallments(ContasData.GeneratedInstallments? generatedInstallments)
    {
        if (generatedInstallments is null)
        {
            return null;
        }

        return new Contas.Api.V1.GeneratedInstallments
        {
            Count = generatedInstallments.Count,
            FirstDueDate = new Contas.Api.V1.LocalDate
            {
                Year = generatedInstallments.FirstDueDate.Year,
                Month = generatedInstallments.FirstDueDate.Month,
                Day = generatedInstallments.FirstDueDate.Day
            }
        };
    }
}
