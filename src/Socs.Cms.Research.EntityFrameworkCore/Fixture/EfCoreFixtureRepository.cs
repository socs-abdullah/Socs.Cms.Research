using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Socs.Cms.Research.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace Socs.Cms.Research.Fixture;

public class EfCoreFixtureRepository(IDbContextProvider<ResearchDbContext> dbContextProvider)
    : EfCoreRepository<ResearchDbContext, Fixture, Guid>(dbContextProvider), IFixtureRepository
{
    public async Task<Fixture> CreateAsync(Guid id, string code, string name, string widget, string teamAName,
        string teamBName, int teamAScore,
        int teamBScore, string location, string stadium, DateTime matchDate)
    {
        var entity = new Fixture(
            id,
            code,
            name,
            widget,
            teamAName,
            teamBName,
            teamAScore,
            teamBScore,
            location,
            stadium,
            matchDate);
        
        await InsertAsync(entity);
        return entity;
    }

    public async Task<List<Fixture>> GetListAsync()
    {
        var dbSet = await GetDbSetAsync();
        var fixtures = dbSet.ToList();
        return fixtures;
    }

    public async Task<Fixture> GetByCode(string code)
    {
        var dbSet = await GetDbSetAsync();
        var fixture = dbSet.FirstOrDefault(f => f.Code == code);
        return fixture;
    }
}