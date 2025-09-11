using System;

namespace Domain.Entities;

public class TypesIdentifications : BaseEntity<int>
{
    public string? Description { get; set; } = default!;
    public string? Sufix { get; set; } = default!;
    public ICollection<Companies>? Companies { get; set; }
}
