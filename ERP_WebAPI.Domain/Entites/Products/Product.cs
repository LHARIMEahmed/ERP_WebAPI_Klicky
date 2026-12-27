using System;
using ERP_WebAPI.Domain.Abstraction.Base;

namespace ERP_WebAPI.Domain.Entites.Products;

public class Product : EntiteAuditable, IEntrepriseEntite
{
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
    public int EntrepriseId { get; set; }
    public string? Description { get; set; }
    public int? CategoryId { get; set; }
    public Category? Category { get; set; }
    public int UnitOfMeasureId { get; set; }
    public UnitOfMeasure UnitOfMeasure { get; set; } = default!;
    public decimal DefaultPrice { get; set; }   
    public decimal? MinQuantity { get; set; } 
    public string? Barcode { get; set; }
    public bool IsActive { get; set; } = true;
}
