using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Socs.Cms.Research.Fixture;

public interface IFixtureRepository : IBasicRepository<Fixture, Guid>
{
    Task<Fixture> CreateAsync(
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
        DateTime matchDate);

    Task<List<Fixture>> GetListAsync();
    
    Task<Fixture> GetByCode(string code);
}