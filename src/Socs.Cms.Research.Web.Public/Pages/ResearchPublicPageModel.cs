using Socs.Cms.Research.Localization;
using Volo.Abp.AspNetCore.Mvc.UI.RazorPages;

namespace Socs.Cms.Research.Web.Public.Pages;

/* Inherit your Page Model classes from this class.
 */
public abstract class ResearchPublicPageModel : AbpPageModel
{
    protected ResearchPublicPageModel()
    {
        LocalizationResourceType = typeof(ResearchResource);
    }
}
