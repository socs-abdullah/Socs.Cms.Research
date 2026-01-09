using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Razor.Internal;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Localization;
using Socs.Cms.Research.Localization;
using Volo.Abp.AspNetCore.Mvc.UI.Layout;

namespace Socs.Cms.Research.Web.Pages;

public class ResearchPageBase : Page
{
    [RazorInject]
    public IStringLocalizer<ResearchResource> L { get; set; }
    [RazorInject]
    public IPageLayout PageLayout { get; set; }
    public override Task ExecuteAsync()
    {
        return Task.CompletedTask;
    }
}