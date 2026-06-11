using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LoanManagement.Entities;

public class Customer
{
    [Key]
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public long PersonalNumber { get; set; }
    public DateTime BirthDate { get; set; }
    public decimal CreditScore { get; set; }
}
