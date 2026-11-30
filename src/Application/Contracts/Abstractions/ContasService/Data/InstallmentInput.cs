namespace Application.Contracts.Abstractions.ContasService.Data;

public class InstallmentInput
{
    public string Value { get; set; } = string.Empty;
    public DateOnly DueDate { get; set; }
    public DateOnly? SchedulingDate { get; set; }
    //public DateOnly? PaidAt { get; set; }
}
