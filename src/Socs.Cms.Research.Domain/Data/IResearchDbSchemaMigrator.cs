using System.Threading.Tasks;

namespace Socs.Cms.Research.Data;

public interface IResearchDbSchemaMigrator
{
    Task MigrateAsync();
}
