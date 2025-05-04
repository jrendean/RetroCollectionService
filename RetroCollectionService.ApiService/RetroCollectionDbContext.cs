
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using RetroCollectionService.DataModels;

namespace RetroCollectionService.ApiService;

public class RetroCollectionDbContext(DbContextOptions<RetroCollectionDbContext> options) : DbContext(options)
{
    public DbSet<Computer> Computers { get; set; }

    public DbSet<Cpu> Cpus { get; set; }

    public DbSet<Ram> Ram { get; set; }

    public DbSet<Motherboard> Motherboards { get; set; }
    
    public DbSet<Drive> Drives { get; set; }
    
    public DbSet<ExpansionCard> ExpansionCards { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
          builder.HasDefaultContainer("RetroCollectionContainer");

          builder.Entity<Computer>()
             .HasPartitionKey(p => p.ObjectType)
             .HasKey(p => p.Id);

          // this puts the cpu as separate document
          // but in ToListAsync() it is not returned
          builder.Entity<Cpu>()
               .HasPartitionKey(p => p.ObjectType)
               .HasKey(p => p.Id);

          builder.Entity<Ram>()
               .HasPartitionKey(p => p.ObjectType)
               .HasKey(p => p.Id);

          builder.Entity<Motherboard>()
               .HasPartitionKey(p => p.ObjectType)
               .HasKey(p => p.Id);

          builder.Entity<Motherboard>()
               .Property(p => p.ExpansionSlots)
               .HasConversion(
                    d => JsonConvert.SerializeObject(d, Formatting.None),
                    s => JsonConvert.DeserializeObject<Dictionary<ExpansionInterfaceTypes, int>>(s));
          builder.Entity<Motherboard>()
               .Property(p => p.MemorySlots)
               .HasConversion(
                    d => JsonConvert.SerializeObject(d, Formatting.None),
                    s => JsonConvert.DeserializeObject<Dictionary<RamPackageTypes, int>>(s));

          builder.Entity<Drive>()
               .HasPartitionKey(p => p.ObjectType)
               .HasKey(p => p.Id);

          builder.Entity<ExpansionCard>()
               .HasPartitionKey(p => p.ObjectType)
               .HasKey(p => p.Id);

     }

     protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
     {
          configurationBuilder
               .Properties<Enum>()
               .HaveConversion<string>();
     }
}