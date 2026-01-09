using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Socs.Cms.Research.Fixture;
using Socs.Cms.Research.Fixtures.Dtos;
using Volo.Abp.Application.Dtos;

namespace Socs.Cms.Research.Fixtures;

public class FixtureAppService(IFixtureRepository fixtureRepository) : ResearchAppService, IFixtureAppService
{
    public Task<List<FixtureWidgetDto>> GetWidgetsAsync()
    {
        throw new NotImplementedException();
    }

    public async Task<FixtureDto> CreateAsync(CreateFixtureDto input)
    {
        var fixture = await fixtureRepository.CreateAsync(
            Guid.NewGuid(),
            input.Code,
            input.Name,
            string.IsNullOrEmpty(input.Widget) ? "Default" : input.Widget,
            input.TeamAName,
            input.TeamBName,
            input.TeamAScore,
            input.TeamBScore,
            input.Location,
            input.Stadium,
            input.MatchDate
        );
        return ObjectMapper.Map<Fixture.Fixture, FixtureDto>(fixture);
    }

    public async Task<FixtureDto> GetAsync(Guid id)
    {
        var fixture = await fixtureRepository.GetAsync(id);
        return ObjectMapper.Map<Fixture.Fixture, FixtureDto>(fixture);
    }

    public async Task<PagedResultDto<FixtureDto>> GetListAsync()
    {
        var fixtures = await fixtureRepository.GetListAsync();

        return new PagedResultDto<FixtureDto>()
        {
            TotalCount = fixtures.Count,
            Items = ObjectMapper.Map<List<Fixture.Fixture>, List<FixtureDto>>(fixtures)
        };
    }

    public async Task<FixtureDto> GetByCode(string code)
    {
        var fixture = await fixtureRepository.GetByCode(code);
        return ObjectMapper.Map<Fixture.Fixture, FixtureDto>(fixture);
    }
}