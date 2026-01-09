using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Socs.Cms.Research.Fixtures.Dtos;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Socs.Cms.Research.Fixtures;

public interface IFixtureAppService : IApplicationService
{
    Task<List<FixtureWidgetDto>> GetWidgetsAsync();
    Task<FixtureDto> CreateAsync(CreateFixtureDto input);
    Task<FixtureDto> GetAsync(Guid id);
    Task<PagedResultDto<FixtureDto>> GetListAsync();
    Task<FixtureDto> GetByCode(string code);
}