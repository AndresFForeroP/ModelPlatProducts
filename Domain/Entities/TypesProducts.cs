using System;

namespace Domain.Entities;

public class TypesProducts : BaseEntity<int>
{
    public string? Description { get; set; }
    public Products? Product { get; set; }
}
