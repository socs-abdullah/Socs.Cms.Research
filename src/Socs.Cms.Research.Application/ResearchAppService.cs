using Socs.Cms.Research.Localization;
using Volo.Abp.Application.Services;

namespace Socs.Cms.Research;

/* Inherit your application services from this class.
 */
public abstract class ResearchAppService : ApplicationService
{
    protected ResearchAppService()
    {
        LocalizationResource = typeof(ResearchResource);
    }
}
