using System;
using Domain.ValueObjects;

namespace Domain.Entities;

public class Customers : BaseEntity<int>
{
    public string? Name { get; set; } = default!;
    public int City_Id { get; set; }
    public int Audience_Id { get; set; }
    public string? Cellphone { get; set; } = default!;
    public string? Email { get; set; } = default!;
    public Address Address { get; set; } = default!;
}
