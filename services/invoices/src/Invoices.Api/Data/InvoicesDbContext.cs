using Invoices.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Invoices.Api.Data;

public class InvoicesDbContext(DbContextOptions<InvoicesDbContext> options) : DbContext(options)
{
    public DbSet<Invoice> Invoices => Set<Invoice>();
}
