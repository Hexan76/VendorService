using Framework.BuildingBlock.Domain;
using System.ComponentModel.DataAnnotations.Schema;
using Volo.Abp.Domain.Entities.Auditing;

namespace Service.Template.Vendors;

[Table(nameof(Vendor))]
public class Vendor : AuditedAggregateRoot<Guid>, IHasDisabled
{
    public string Name { get; set; } = default!;
    public string Slug { get; set; } = default!;
    public string? ImageUrl { get; set; }
    public string? BannerUrl { get; set; }
    public bool IsDisabled { get; set; }
}
