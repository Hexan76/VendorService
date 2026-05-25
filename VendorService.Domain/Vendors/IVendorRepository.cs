using Framework.BuildingBlock.Domain.Shared;
using Volo.Abp.Domain.Repositories;

namespace Service.Template.Vendors;

public interface IVendorRepository : IRepository<Vendor, Guid>
{
    Task<(IEnumerable<Vendor> Items, int Total)> PaginatedFilterAsync(FilterGroup filterGroup, int skip = 0, int totalCount = 10, string sort = "");
    //cusomize method
}
