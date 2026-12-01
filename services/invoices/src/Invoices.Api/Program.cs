using Invoices.Api.Data;
using Invoices.Api.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<InvoicesDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.MapPost("/invoices", async (CreateInvoiceRequest request, InvoicesDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(request.CustomerName) || request.Amount <= 0)
        return Results.BadRequest("Customer name is required and amount must be greater than 0.");

    var invoice = new Invoice
    {
        CustomerName = request.CustomerName,
        Amount = request.Amount,
        Currency = request.Currency ?? "CAD"
    };
    db.Invoices.Add(invoice);
    await db.SaveChangesAsync();
    return Results.Created($"/invoices/{invoice.Id}", invoice);
});

app.MapGet("/invoices", async (InvoicesDbContext db) =>
    await db.Invoices.OrderByDescending(i => i.CreatedAt).ToListAsync());

app.MapGet("/invoices/{id:guid}", async (Guid id, InvoicesDbContext db) =>
    await db.Invoices.FindAsync(id) is Invoice invoice ? Results.Ok(invoice) : Results.NotFound());

app.Run();

public record CreateInvoiceRequest(string CustomerName, decimal Amount, string? Currency);
