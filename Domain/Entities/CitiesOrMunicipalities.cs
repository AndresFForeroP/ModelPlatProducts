using System;

namespace Domain.Entities;

public class CitiesOrMunicipalities : BaseEntity<string>
{
    public string? Name { get; set; } = default!;
    public string? StateReg_Id { get; set; } = default!;
    public StateOrRegions? StateOrRegion { get; set; } = default!;
    public ICollection<Companies>? Companies { get; set; } = default!;
    public ICollection<Customers>? Customers { get; set; } = default!;
}
