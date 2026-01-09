using Socs.Cms.Research.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace Socs.Cms.Research.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class ResearchController : AbpControllerBase
{
    protected ResearchController()
    {
        LocalizationResource = typeof(ResearchResource);
    }
}
