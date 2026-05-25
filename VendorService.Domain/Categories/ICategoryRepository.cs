using Framework.BuildingBlock.Domain.Shared;
using Volo.Abp.Domain.Repositories;

namespace Service.Template.Categorys;

public interface ICategoryRepository : IRepository<Category, Guid>
{
    Task<(IEnumerable<Category> Items, int Total)> PaginatedFilterAsync(FilterGroup filterGroup, int skip = 0, int totalCount = 10, string sort = "");
    //cusomize method
}
