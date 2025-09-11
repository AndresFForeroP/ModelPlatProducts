using System;
using Domain.ValueObjects;

namespace Domain.Entities;

public class Companies : BaseEntity<string>
{
    public int Type_Id { get; set; }
    public string? Name { get; set; } = default!;
    public int Category_Id { get; set; }
    public string? City_Id { get; set; } = default!;
    public int Audience_Id { get; set; }
    public string? Cellphone { get; set; } = default!;
    public string? Email { get; set; }
    public CitiesOrMunicipalities? CityOrMunicipality { get; set; }
    public TypesIdentifications? TypeIdentification { get; set; }
    public Categories? Category { get; set; }
    public ICollection<MemberShipPeriods>? MemberShipPeriods { get; set; }
    public ICollection<CompanyProducts>? CompanyProducts { get; set; }
    public ICollection<Rates>? Rates { get; set; }
    public ICollection<Audiences>? Audiences { get; set; }
    public ICollection<Favorites>? Favorites { get; set; } 
}
