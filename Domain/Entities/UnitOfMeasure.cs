using System;

namespace Domain.Entities;

public class UnitOfMeasure : BaseEntity<int>
{
    public string? Description { get; set; }
    public ICollection<CompanyProducts>? CompanyProducts { get; set; }
}
