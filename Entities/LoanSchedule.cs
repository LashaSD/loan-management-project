using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using LoanManagement.Enums;

namespace LoanManagement.Entities;

public class LoanSchedule
{
    [Key]
    public int Id { get; set; }

    [ForeignKey(nameof(Loan))]
    public int LoanId { get; set; }

    public decimal Pmt { get; set; }

    public DateTime Date { get; set; }

    public Loan Loan { get; set; } = null!;

    public DateTime? PaidDate { get; set; }
}
