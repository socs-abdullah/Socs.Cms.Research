using Volo.Abp.Ui.Branding;
using Volo.Abp.DependencyInjection;
using Microsoft.Extensions.Localization;
using Socs.Cms.Research.Localization;

namespace Socs.Cms.Research.Web.Public;

[Dependency(ReplaceServices = true)]
public class ResearchBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<ResearchResource> _localizer;

    public ResearchBrandingProvider(IStringLocalizer<ResearchResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}
