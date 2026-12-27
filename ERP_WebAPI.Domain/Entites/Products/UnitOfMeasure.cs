using System;
using ERP_WebAPI.Domain.Abstraction.Base;

namespace ERP_WebAPI.Domain.Entites.Products;

public class UnitOfMeasure : EntiteAuditable,IEntrepriseEntite
{
    public string Name { get; set; } = default!;
    public int EntrepriseId { get; set; }
    public string Symbol { get; set; } = default!;
    public ICollection<Product> Products { get; set; } = new List<Product>();
}
