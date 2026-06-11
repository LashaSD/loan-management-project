using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using LoanManagement.Enums;

namespace LoanManagement.Entities;

public class Loan
{
    [Key]
    public int Id { get; set; }

    [ForeignKey(nameof(Customer))]
    public int CustomerId { get; set; }
    public decimal Amount { get; set; }
    public decimal InterestRate { get; set; }
    public int TermMonths { get; set; }
    public decimal MonthlyPayment { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public LoanStatus Status { get; set; } = LoanStatus.Pending;

    public Customer Customer { get; set; } = null!;
    public ICollection<LoanSchedule> Schedules { get; set; } = new List<LoanSchedule>();
}
