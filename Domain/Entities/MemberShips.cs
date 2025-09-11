using System;

namespace Domain.Entities;

public class MemberShips : BaseEntity<int>
{
    public string? Name { get; set; }
    public string? Description { get; set; }
    public ICollection<MemberShipPeriods>? MemberShipPeriods { get; set; }
}
