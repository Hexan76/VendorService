using Framework.BuildingBlock.Application;
using Microsoft.Extensions.DependencyInjection;
using Service.Template.Application.Contracts;
using Service.Template.Domain;
using Volo.Abp.AutoMapper;
using Volo.Abp.Modularity;

namespace Service.Template.Application;

[DependsOn(
    typeof(AbpLuckyPennyAutoMapperModule),
    typeof(BuildingBlockApplicationModule),
    typeof(VendorServiceDomainModule),
    typeof(VendorServiceApplicationContractsModule)
    )]
public class VendorServiceApplicationModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddAutoMapperObjectMapper<VendorServiceApplicationModule>();

        Configure<AbpAutoMapperOptions>(options =>
        {
            options.AddMaps<VendorServiceApplicationModule>(validate: true);
        });

        context.Services.AddMediatR(options =>
        {
            options.RegisterServicesFromAssembly(typeof(VendorServiceApplicationModule).Assembly);
        });

    }
}
