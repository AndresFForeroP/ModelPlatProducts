using System;

namespace Domain.Entities;

public class Rates : BaseEntity<int>
{
    public int Customer_Id { get; set; }
    public int Company_Id { get; set; }
    public int Poll_Id { get; set; }
    public DateTime? DateRating { get; set; }
    public decimal Rating { get; set; }
    public Customers? Customer { get; set; }
    public Companies? Company { get; set; }
    public Polls? Poll { get; set; } 
}
