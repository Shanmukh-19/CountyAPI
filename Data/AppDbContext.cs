using System;
namespace CountryApi.Data;
using Microsoft.EntityFrameworkCore;
using CountryApi.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Country> Countries { get; set; }
    public DbSet<Currency> Currencies { get; set; }
    public DbSet<Language> Languages { get; set; }
    public DbSet<TopLevelDomain> TopLevelDomains { get; set; }
}