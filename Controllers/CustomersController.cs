using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using LoanManagement.Context;
using LoanManagement.Dtos.Requests;
using LoanManagement.Dtos;
using LoanManagement.Entities;

namespace LoanManagement.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    public readonly AppDbContext context;
    public CustomersController(AppDbContext context)
    {
        this.context = context;
    }

    [HttpGet("loans")]
    public async Task<IActionResult> GetLoanHistory([FromQuery] int customerId)
    {
        Customer? customer = await this.context.Customers.FindAsync(customerId);
        if (customer is null) {
            return NotFound("customer with that id was not found.");
        }

        var loans = await context.Loans
            .Where(l => l.CustomerId == customerId)
            .ToListAsync();

        foreach (var loan in loans) {
            await LoansController.UpdateLoanStatusAsync(this.context, loan);
        }
        await this.context.SaveChangesAsync();

        var loanDtos = loans.Select(l => new LoanDto
        {
            Id = l.Id,
            CustomerId = l.CustomerId,
            Amount = l.Amount,
            InterestRate = l.InterestRate,
            TermMonths = l.TermMonths,
            MonthlyPayment = l.MonthlyPayment,
            Status = l.Status
        }).ToList();

        return Ok(loanDtos);
    }
}
