using LoanManagement.Entities;
using Microsoft.EntityFrameworkCore;

namespace LoanManagement.Context;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Loan> Loans => Set<Loan>();
    public DbSet<LoanSchedule> LoanSchedules => Set<LoanSchedule>();
}
