using System;
using System.Reflection;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class MPPDbcontext : DbContext
{
    public MPPDbcontext(DbContextOptions<MPPDbcontext> options) : base(options)
    {

    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}
