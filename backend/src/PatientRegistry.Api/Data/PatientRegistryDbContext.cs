using Microsoft.EntityFrameworkCore;
using PatientRegistry.Api.Domain;

namespace PatientRegistry.Api.Data;

public class PatientRegistryDbContext(DbContextOptions<PatientRegistryDbContext> options) : DbContext(options)
{
    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<Condition> Conditions => Set<Condition>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
        => modelBuilder.ApplyConfigurationsFromAssembly(typeof(PatientRegistryDbContext).Assembly);
}