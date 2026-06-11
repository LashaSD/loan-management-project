namespace LoanManagement.Dtos.Requests;

public class CreateApplicationRequest
{
    public int CustomerId { get; set; }
    public decimal Amount { get; set; }
    public decimal InterestRate { get; set; }
    public int TermMonths { get; set; }
}
