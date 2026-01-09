using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Auditing;

namespace Socs.Cms.Research.Fixtures.Dtos;

public class FixtureDto : EntityDto<Guid>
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