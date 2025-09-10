using System;

namespace Domain.Entities;

public class SubDivisionCategories : BaseEntity<int>
{
    public string? Description { get; set; } = default!;
    public IComparable<StateOrRegions>? StateOfRegions { get; set; }
}
