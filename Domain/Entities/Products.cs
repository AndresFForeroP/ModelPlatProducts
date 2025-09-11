using System;

namespace Domain.Entities;

public class Products : BaseEntity<int>
{
    public string? Name { get; set; } = default!;
    public string? Detail { get; set; } = default!;
    public decimal Price { get; set; }
    public int TypeProduct_Id { get; set; }
    public string? Image { get; set; } = default!;
    public CompanyProducts? CompanyProduct { get; set; }
    public TypesProducts? TypeProduct { get; set; }
    public ICollection<Quality_Products>? Quality_Products { get; set; }
}
