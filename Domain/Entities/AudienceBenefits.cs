using System;

namespace Domain.Entities;

public class AudienceBenefits
{
    public int Audience_Id { get; set; }
    public int Benefit_Id { get; set; }
    public Audiences? Audience { get; set; }
    public Benefits? Benefit { get; set; }
}
