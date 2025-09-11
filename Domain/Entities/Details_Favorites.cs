using System;

namespace Domain.Entities;

public class Details_Favorites : BaseEntity<int>
{
    public int Favorie_Id { get; set; }
    public int Product_id { get; set; }
    public Favorites? Favorite { get; set; }
    public Products? Product { get; set; }
}
