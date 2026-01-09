using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Socs.Cms.Research.Fixtures;
using Socs.Cms.Research.Fixtures.Dtos;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.AspNetCore.Mvc.UI.Widgets;

namespace Socs.Cms.Research.Web.Public.Pages.Fixtures;

[Widget(AutoInitialize = true)]
[ViewComponent(Name = "Fixture")]
public class FixtureViewComponent(IFixtureAppService fixtureAppService) : AbpViewComponent
{
    public FixtureViewModel WidgetModel { get; set; }
    public virtual async Task<IViewComponentResult> InvokeAsync(string code)
    {
        var fixtureDto = await fixtureAppService.GetByCode(code);
        WidgetModel = new FixtureViewModel()
        {
            Code = fixtureDto.Code,
            Widget = fixtureDto.Widget,
            Name = fixtureDto.Name,
            TeamAName = fixtureDto.TeamAName,
            TeamBName = fixtureDto.TeamBName,
            Location = fixtureDto.Location,
            Stadium = fixtureDto.Stadium,
            TeamAScore = fixtureDto.TeamAScore,
            TeamBScore = fixtureDto.TeamBScore,
            MatchDate = fixtureDto.MatchDate
        };
        return View("~/Pages/Fixtures/Default.cshtml", WidgetModel);
    }

    public class FixtureViewModel
    {
        public string Code { get; set; }
        public string Widget { get; set; }
        public string Name { get; set; }
        public string TeamAName { get; set; }
        public string TeamBName { get; set; }
        public int TeamAScore { get; set; }
        public int TeamBScore { get; set; }
        public string Location { get; set; }
        public string Stadium { get; set; }
        public DateTime MatchDate { get; set; }
    }
}