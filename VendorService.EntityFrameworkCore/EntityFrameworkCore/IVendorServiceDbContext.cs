using Service.Template.Domain;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace Service.Template.EntityFrameworkCore;

[ConnectionStringName(VendorServiceDbProperties.ConnectionStringName)]
public interface IVendorServiceDbContext : IEfCoreDbContext
{
    /* Add DbSet for each Aggregate Root here. Example:
     * DbSet<Question> Questions { get; }
     */
}
