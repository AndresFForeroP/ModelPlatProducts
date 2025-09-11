using System;

namespace Domain.Entities;

public class Audiences : BaseEntity<int>
{
    public string? Description { get; set; }
    public ICollection<Companies>? Companies { get; set; }
    public ICollection<AudienceBenefits>? AudienceBenefits { get; set; }
    public ICollection<Customers>? Customers { get; set; }
}
