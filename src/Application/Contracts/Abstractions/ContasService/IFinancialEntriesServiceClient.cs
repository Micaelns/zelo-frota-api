using Application.Contracts.Abstractions.ContasService.Request;
using Application.Contracts.Abstractions.ContasService.Response;
using Application.DTO;

namespace Application.Contracts.Abstractions.ContasService;

public interface IFinancialEntriesServiceClient
{
    public Task<Result<CreateFinancialEntryResponse>> CreateAsync(CreateFinancialEntryRequest createFinancialEntryRequest);
    public Task<Result<CreateFinancialEntryResponse>> GetFinancialEntry(GetFinancialEntryRequest getFinancialEntryRequest);

    //rpc GetFinancialEntry(GetFinancialEntryRequest) returns(GetFinancialEntryResponse);
    //rpc SettleInstallment(SettleInstallmentRequest) returns(SettleInstallmentResponse);
    //rpc AdjustInstallment(AdjustInstallmentRequest) returns(AdjustInstallmentResponse);
    //rpc CancelFinancialEntry(CancelFinancialEntryRequest) returns(CancelFinancialEntryResponse);
}