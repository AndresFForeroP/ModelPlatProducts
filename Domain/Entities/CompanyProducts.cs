using System;

namespace Domain.Entities;

public class CompanyProducts : BaseEntity<string>
{
    public int Company_Id { get; set; }
    public int Product_Id { get; set; }
    public decimal Price { get; set; }
    public int UnitMeasure_Id { get; set; }
    public Products? Product { get; set; }
    public UnitOfMeasure? UnitOfMeasure { get; set; }
    public Companies? Company { get; set; }
}
