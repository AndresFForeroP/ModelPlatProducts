using System;

namespace Domain.Entities;

public class Countries : BaseEntity<string>
{
    public string? Name { get; set; } = default!;
    public string? AlfaIsoTwo { get; set; } = default!;
    public string? AlfaIsoThree { get; set; } = default!;
    public ICollection<StateOrRegions>? StatesOrRegions { get; set; }
}
