using System;

namespace Domain.Entities;

public class Polls : BaseEntity<int>
{
    public string? Name { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public int CategoryPoll_Id { get; set; }
    public ICollection<Quality_Products>? Quality_Products { get; set; }
    public ICollection<Rates>? Rates { get; set; }
    public Categories_Polls? Categories_Poll { get; set; }
}
