using System.Data;
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options): DbContext(options)
{
    public DbSet<Person> Peoples{get;set;}
    public DbSet<City> Cities{get;set;}
    public DbSet<Country> Countries{get;set;}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<City>()
            .HasOne<Country>()
            .WithMany()
            .HasForeignKey(x => x.CountryId);

        modelBuilder.Entity<Person>()
            .HasOne<City>()
            .WithMany()
            .HasForeignKey(x => x.CityId);
    }
}
