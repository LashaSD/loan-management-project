namespace LoanManagement.Dtos.Requests;

public class MakePaymentRequest
{
    public int LoanId { get; set; }
    public decimal Amount { get; set; }
}
