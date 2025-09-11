using System;

namespace Domain.Entities;

public class Categories_Polls : BaseEntity<int>
{
    public string? Name { get; set; }
    public ICollection<Polls>? Polls { get; set; }
}
