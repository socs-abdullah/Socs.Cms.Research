using System;
using System.Threading.Tasks;
using Socs.Cms.Research.Galleries.Dtos;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Socs.Cms.Research.Galleries;

public interface IGalleryAppService : IApplicationService
{
    Task<GalleryDto> CreateAsync(CreateUpdateGalleryDto input);
    Task<GalleryDto> GetByIdAsync(Guid id);
    Task<PagedResultDto<GalleryDto>> GetAllAsync();
}