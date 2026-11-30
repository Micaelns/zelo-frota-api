namespace Application.Contracts.Abstractions.ContasService.Data;

public class ManualInstallments(List<InstallmentInput> installments)
{
    public readonly List<InstallmentInput> Installments = installments;
}
