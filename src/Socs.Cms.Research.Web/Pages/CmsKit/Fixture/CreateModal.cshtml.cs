using System;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Socs.Cms.Research.Fixture;
using Socs.Cms.Research.Fixtures;
using Socs.Cms.Research.Fixtures.Dtos;
using Volo.Abp.AspNetCore.Mvc.UI.Bootstrap.TagHelpers.Form;
using Volo.Abp.Validation;

namespace Socs.Cms.Research.Web.Pages.CmsKit.Fixture;

public class CreateModal(IFixtureAppService fixtureAppService) : ResearchPageModel
{
    [BindProperty]
    public CreateFixtureDto ViewModel { get; set; }
    
    public void OnGet()
    {
        ViewModel = new CreateFixtureDto()
        {
            Code = Path.GetRandomFileName().Replace(".", string.Empty).Substring(0, 8)
        };
    }

    public async Task OnPostAsync()
    {
        await fixtureAppService.CreateAsync(ViewModel);
    }
}