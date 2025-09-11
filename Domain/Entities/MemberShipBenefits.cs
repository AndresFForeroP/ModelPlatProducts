using System;

namespace Domain.Entities;

public class MemberShipBenefits : BaseEntity<int>
{
    public int MemberShipPedi_Id { get; set; }
    public int Benefit_Id { get; set; }
    public MemberShipPeriods? MemberShipPeriod { get; set; }
    public Benefits? Benefit { get; set; }
}
