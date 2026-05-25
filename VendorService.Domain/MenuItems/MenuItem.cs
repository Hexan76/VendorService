using Framework.BuildingBlock.Domain;
using Service.Template.Categories;
using Service.Template.Vendors;
using System.ComponentModel.DataAnnotations.Schema;
using Volo.Abp.Domain.Entities.Auditing;

namespace Service.Template.MenuItems;

[Table(nameof(MenuItem))]
public class MenuItem : AuditedAggregateRoot<Guid>, IHasDisabled
{
    public string Name { get; set; } = default!;
    public string Slug { get; set; } = default!;
    public string? Description { get; set; }
    public int SortOrder { get; set; }
    public bool IsDisabled { get; set; }
    public string? ImageUrl { get; set; }
    public virtual Category Category { get; set; } = default!;
    public virtual Guid CategoryId { get; set; }
    public virtual Vendor Vendor { get; set; } = default!;
    public virtual Guid VendorId { get; set; }
}
