using System;

namespace Domain.Entities;

public class Benefits : BaseEntity<int>
{
    public string? Description { get; set; }
    public string? Detail { get; set; }
    public ICollection<MemberShipBenefits>? MemberShipBenefits { get; set; }
    public ICollection<AudienceBenefits>? AudienceBenefits { get; set; }
}
