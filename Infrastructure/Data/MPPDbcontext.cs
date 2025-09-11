using System;
using System.Reflection;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class MPPDbcontext : DbContext
{
    // public DbSet<Countries> Countries { get; set; } = default!;
    // public DbSet<StateOrRegions> StatesOrRegions { get; set; } = default!;
    // public DbSet<CitiesOrMunicipalities> CitiesOrMunicipalities { get; set; } = default!;
    // public DbSet<SubDivisionCategories> SubdivisionCategories { get; set; } = default!;
    // public DbSet<Categories> Categories { get; set; } = default!;
    // public DbSet<Companies> Companies { get; set; } = default!;
    // public DbSet<TypesIdentifications> TypesIdentifications { get; set; } = default!;
    // public DbSet<MemberShips> Memberships { get; set; } = default!;
    // public DbSet<Periods> Periods { get; set; } = default!;
    // public DbSet<MemberShipPeriods> MembershipPeriods { get; set; } = default!;
    // public DbSet<Benefits> Benefits { get; set; } = default!;
    // public DbSet<Audiences> Audiences { get; set; } = default!;
    // public DbSet<AudienceBenefits> AudienceBenefits { get; set; } = default!;
    // public DbSet <MemberShipBenefits> MembershipBenefits { get; set; } = default!;
    // public DbSet<Customers> Customers { get; set; } = default!;
    // public DbSet<Products> Products { get; set; } = default!;
    // public DbSet<CompanyProducts> CompanyProducts { get; set; } = default!;
    // public DbSet<UnitOfMeasure> UnitsOfMeasure { get; set; } = default!;
    // public DbSet<Favorites> Favorites { get; set; } = default!;
    // public DbSet<Details_Favorites> DetailsFavorites { get; set; } = default!;
    // public DbSet<Rates> Rates { get; set; } = default!;
    // public DbSet<Polls> Polls { get; set; } = default!;
    // public DbSet<Categories_Polls> CategoriesPolls { get; set; } = default!;
    // public DbSet<Quality_Products> QualityProducts { get; set; } = default!;
    // public DbSet<TypesProducts> TypesProducts { get; set; } = default!;
    public MPPDbcontext(DbContextOptions<MPPDbcontext> options) : base(options)
    {
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}
