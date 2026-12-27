using System;
using ERP_WebAPI.Domain.Abstraction.Base;
using ERP_WebAPI.Domain.Entites.Purchase;
using ERP_WebAPI.Domain.Enums.ExpensesEnum;
using ERP_WebAPI.Domain.Enums.HREnums;

namespace ERP_WebAPI.Domain.Entites.Expenses;

public class Expense : EntiteAuditable,IEntrepriseEntite
{
    public int EntrepriseId { get; set; }
    public string Description { get; set; }
    public int? SupplierId { get; set; }
    public Supplier? Supplier { get; set; }
    public string? VendorName { get; set; }
    public decimal Amount { get; set; }
    public DateTime ExpenseDate { get; set; }
    public ExpenseStatus Status { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public string? Notes { get; set; }
    public string? ReferenceNumber { get; set; }
    public int ExpenseCategoryId { get; set; }
    public ExpenseCategory Category { get; set; } = null!;
    public bool IsArchived { get; set; }
}
