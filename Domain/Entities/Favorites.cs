using System;

namespace Domain.Entities;

public class Favorites : BaseEntity<int>
{
    public int Customer_id { get; set; }
    public string Comoany_id { get; set; } = default!;
    public Customers? Customer { get; set; }
    public Companies? Company { get; set; }
}
