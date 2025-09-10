using System;

namespace Domain.Entities;

public class StateOrRegions : BaseEntity<String>
{
    public string? Name { get; set; } = default!;
    public string? Country_Id { get; set; } = default!;
    public string? Code3166 { get; set; } = default!;
    public int Subdivision_Id { get; set; }
    public Countries? Country { get; set; }
    public SubDivisionCategories? SubDivisionCategory { get; set; }
    public ICollection<CitiesOrMunicipalities>?  CitiesOrMunicipalities{ get; set;}
}
