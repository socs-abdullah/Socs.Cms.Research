using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Socs.Cms.Research.Gallery;

public interface IGalleryRepository : IRepository<Gallery, Guid>
{
    Task<Gallery> CreateAsync(string title, string description);
}