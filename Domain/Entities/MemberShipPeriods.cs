using System;

namespace Domain.Entities;

public class MemberShipPeriods : BaseEntity<int>
{
    public int MemberShip_Id { get; set; }
    public int Period_Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int Company_Id { get; set; }
    public Companies? Company { get; set; }
    public MemberShips? MemberShip { get; set; }
    public Periods? Period { get; set; }
    public ICollection<MemberShipBenefits>? MemberShipBenefits { get; set; }
}
