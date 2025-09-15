using System;

namespace Domain.Entities;

public class Quality_Products : BaseEntity<int>
{
    public int Product_id { get; set; }
    public int Customer_id { get; set; }
    public int Poll_id { get; set; }
    public string? Company_id { get; set; } = default!;
    public DateTime? DateRating { get; set; }
    public decimal Rating { get; set; }
    public Products? Product { get; set; }
    public Customers? Customer { get; set; }
    public Polls? Poll { get; set; }
    public Companies? Company { get; set; }
}
