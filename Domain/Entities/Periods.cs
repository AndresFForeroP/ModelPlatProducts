using System;

namespace Domain.Entities;

public class Periods : BaseEntity<int>
{
    public string? Description { get; set; }
    public string? Name { get; set; }
    public ICollection<MemberShipPeriods>? MemberShipPeriod { get; set; }
}
