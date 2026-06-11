namespace LoanManagement.Dtos;

public class CustomerDto
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public Int64 PersonalNumber { get; set; }
    public DateTime BirthDate { get; set; }
    public decimal CreditScore { get; set; }
}
