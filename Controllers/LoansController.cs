using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LoanManagement.Context;
using LoanManagement.Dtos;
using LoanManagement.Dtos.Requests;
using LoanManagement.Entities;
using LoanManagement.Enums;

namespace LoanManagement.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LoansController : ControllerBase
{
    public readonly AppDbContext context;
    public LoansController(AppDbContext context)
    {
        this.context = context;
    }

    public static async Task UpdateLoanStatusAsync(AppDbContext context, Loan loan)
    {
        if (
            loan.Status == LoanStatus.Closed
            || loan.Status == LoanStatus.Pending
            || loan.Status == LoanStatus.Rejected
        ) {
            return;
        }

        var next_schedule = await context.LoanSchedules
            .Where(s => s.LoanId == loan.Id && s.PaidDate == null)
            .OrderBy(s => s.Date)
            .FirstOrDefaultAsync();

        if (next_schedule == null) {
            loan.Status = LoanStatus.Closed;
        } else if (next_schedule.Date < DateTime.UtcNow) {
            loan.Status = LoanStatus.Overdue;
        }
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetLoanStatus(int id)
    {
        Loan? loan = await this.context.Loans.FindAsync(id);
        if (loan is null) {
            return NotFound("loan not found.");
        }

        await UpdateLoanStatusAsync(this.context, loan);
        await this.context.SaveChangesAsync();
        return Ok(loan.Status);
    }

    [HttpPost("CreateApplication")]
    public async Task<IActionResult> CreateApplication([FromBody] CreateApplicationRequest request)
    {
        Customer? customer = await this.context.Customers.FindAsync(request.CustomerId);
        if (customer is null) {
            return NotFound("customer with that id not found");
        }

        Loan loan = new Loan
        {
            CustomerId = request.CustomerId,
            Amount = request.Amount,
            InterestRate = request.InterestRate,
            TermMonths = request.TermMonths,
        };

        if (request.Amount < 500 || request.Amount > 50000) {
            loan.Status = LoanStatus.Rejected;
        }

        if (request.TermMonths < 6 || request.TermMonths > 60) {
            loan.Status = LoanStatus.Rejected;
        }

        int age = DateTime.UtcNow.Year - customer.BirthDate.Year;
        if (age < 18) {
            loan.Status = LoanStatus.Rejected;
        }

        if (customer.CreditScore < 300) {
            loan.Status = LoanStatus.Rejected;
        }

        if (loan.Status == LoanStatus.Pending)
        {
            if (request.InterestRate == 0) {
                loan.MonthlyPayment = Math.Round(request.Amount / request.TermMonths, 2);
            } else {
                decimal monthlyRate = request.InterestRate / 12 / 100;
                double r = (double)monthlyRate;
                double p = (double)request.Amount;
                int n = request.TermMonths;
                double payment = p * (r * Math.Pow(1 + r, n)) / (Math.Pow(1 + r, n) - 1);

                loan.MonthlyPayment = Math.Round((decimal)payment, 2);
            }

            loan.Status = LoanStatus.Approved;
        }


        this.context.Loans.Add(loan);
        await this.context.SaveChangesAsync();

        var schedules = new List<LoanSchedule>();

        for (int i = 1; i <= loan.TermMonths; ++i)
        {
            schedules.Add(new LoanSchedule
                    {
                        LoanId = loan.Id,
                        Pmt = loan.MonthlyPayment,
                        Date = DateTime.UtcNow.Date.AddMonths(i)
                    });
        }


        this.context.LoanSchedules.AddRange(schedules);
        await this.context.SaveChangesAsync();

        return Ok();
    }
}
