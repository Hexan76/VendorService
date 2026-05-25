using Service.Template.Domain;
using Microsoft.EntityFrameworkCore;

using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;
using System.Reflection;

namespace Service.Template.EntityFrameworkCore;

[ConnectionStringName(VendorServiceDbProperties.ConnectionStringName)]
public class VendorServiceDbContext : AbpDbContext<VendorServiceDbContext>, IVendorServiceDbContext
{
    /* Add DbSet for each Aggregate Root here. Example:
     * public DbSet<Question> Questions { get; set; }
     */

    public VendorServiceDbContext(DbContextOptions<VendorServiceDbContext> options)
        : base(options)
    {
        
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseLazyLoadingProxies()
        ;
    }
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.RegisterEntityConfigurations(Assembly.GetExecutingAssembly());
    }
}
