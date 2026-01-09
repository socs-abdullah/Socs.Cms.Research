using System;
using Volo.Abp.Application.Dtos;

namespace Socs.Cms.Research.GalleryImages.Dtos;

public class GalleryImageDto : CreationAuditedEntityDto<Guid>
{
    public Guid GalleryId { get; set; }
    public string Description { get; set; }
    public Guid CoverImageMediaId { get; set; }
}