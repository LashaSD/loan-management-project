using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LoanManagement.Context;
using LoanManagement.Dtos.Requests;
using LoanManagement.Enums;

namespace LoanManagement.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    public readonly AppDbContext context;
    public PaymentsController(AppDbContext context)
    {
        this.context = context;
    }

    [HttpPost]
    public async Task<IActionResult> MakePayment([FromBody] MakePaymentRequest request)
    {
        if (request.Amount <= 0) {
            return BadRequest();
        }

        var loan = await this.context.Loans.FindAsync(request.LoanId);
        if (loan is null) {
            return NotFound("loan not found.");
        }

        if (
            loan.Status == LoanStatus.Rejected
            || loan.Status == LoanStatus.Closed
        ) {
            return BadRequest("rejected and closed loans cannot be paid");
        }

        var next_schedule = await this.context.LoanSchedules
            .Where(s => s.LoanId == request.LoanId && s.PaidDate == null)
            .OrderBy(s => s.Date)
            .FirstOrDefaultAsync();

        if (next_schedule is null) {
            return BadRequest("this loan has no installments left.");
        }

        if (request.Amount != next_schedule.Pmt) {
            return BadRequest($"payment must be exactly {next_schedule.Pmt}");
        }

        next_schedule.PaidDate = DateTime.UtcNow;
        await this.context.SaveChangesAsync();

        return Ok();
    }
}
