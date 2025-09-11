using System;

namespace Domain.Entities;

public class Categories : BaseEntity<int>
{
    public string? Desciption { get; set; } = default!;
    public ICollection<Companies>? Companies { get; set; }
}
