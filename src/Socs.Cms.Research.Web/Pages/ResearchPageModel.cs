using Socs.Cms.Research.Localization;
using Volo.Abp.AspNetCore.Mvc.UI.RazorPages;

namespace Socs.Cms.Research.Web.Pages;

public abstract class ResearchPageModel : AbpPageModel
{
    protected ResearchPageModel()
    {
        LocalizationResourceType = typeof(ResearchResource);
    }
}
