using Socs.Cms.Research.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace Socs.Cms.Research.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(ResearchEntityFrameworkCoreModule),
    typeof(ResearchApplicationContractsModule)
)]
public class ResearchDbMigratorModule : AbpModule
{
}
