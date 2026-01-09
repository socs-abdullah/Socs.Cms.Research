using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Socs.Cms.Research.Data;
using Volo.Abp.DependencyInjection;

namespace Socs.Cms.Research.EntityFrameworkCore;

public class EntityFrameworkCoreResearchDbSchemaMigrator
    : IResearchDbSchemaMigrator, ITransientDependency
{
    private readonly IServiceProvider _serviceProvider;

    public EntityFrameworkCoreResearchDbSchemaMigrator(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task MigrateAsync()
    {
        /* We intentionally resolving the ResearchDbContext
         * from IServiceProvider (instead of directly injecting it)
         * to properly get the connection string of the current tenant in the
         * current scope.
         */

        await _serviceProvider
            .GetRequiredService<ResearchDbContext>()
            .Database
            .MigrateAsync();
    }
}
