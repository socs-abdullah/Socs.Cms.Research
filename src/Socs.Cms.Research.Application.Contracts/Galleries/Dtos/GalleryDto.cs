using System;
using Volo.Abp.Application.Dtos;

namespace Socs.Cms.Research.Galleries.Dtos;

public class GalleryDto : CreationAuditedEntityDto<Guid>
{
    public string Title { get; set; }
    public string Description { get; set; }
}