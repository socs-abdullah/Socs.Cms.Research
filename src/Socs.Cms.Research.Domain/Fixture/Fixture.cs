using System;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Socs.Cms.Research.Fixture;

public class Fixture : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    public virtual string Code { get; protected set; }
    public virtual string Widget { get; set; }
    public virtual string Name { get; set; }
    public virtual string TeamAName { get; set; }
    public virtual string TeamBName { get; set; }
    public virtual int TeamAScore { get; set; }
    public virtual int TeamBScore { get; set; }
    public virtual string Location { get; set; }
    public virtual string Stadium { get; set; }
    public virtual DateTime MatchDate { get; set; }
    public Guid? TenantId { get; }

    protected Fixture()
    {
    }

    public Fixture(
        Guid id, 
        string code, 
        string name,
        string widget,
        string teamAName, 
        string teamBName,
        int teamAScore,
        int teamBScore,
        string location,
        string stadium,
        DateTime matchDate,
        Guid? tenantId = null) : base(id)
    {
        Widget = widget;
        Code = code;
        Name = name;
        TeamAName = teamAName;
        TeamBName = teamBName;
        TeamAScore = teamAScore;
        TeamBScore = teamBScore;
        Location = location;
        Stadium = stadium;
        MatchDate = matchDate;
        TenantId = tenantId;
    }
}