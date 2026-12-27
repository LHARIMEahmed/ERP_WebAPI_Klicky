using System;
using ERP_WebAPI.Domain.Abstraction.Base;

namespace ERP_WebAPI.Domain.Entites.Expenses;

public class ExpenseCategory : EntiteAuditable, IEntrepriseEntite
{
    public int EntrepriseId { get; set; }
    public string Name { get; set;}
    public string? Description { get; set; }
    public bool IsArchived { get; set; }
    public ICollection<Expense> Expenses { get; set; } = new List<Expense>();
}
