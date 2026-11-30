namespace Application.Contracts.Abstractions.ContasService.Data;

public class Installment
{
    public string Id { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public DateTime DueDate { get; set; }
    public DateTime SchedulingDate { get; set; }
    public DateTime PaidAt { get; set; }
    public string TransactionCode { get; set; } = string.Empty;
    public string OriginalValue {  get; set; } = string.Empty;
    public string ReasonChange {  get; set; } = string.Empty;
}
