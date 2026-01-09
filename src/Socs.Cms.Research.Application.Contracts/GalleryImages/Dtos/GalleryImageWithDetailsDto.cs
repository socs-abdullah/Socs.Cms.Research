using System;
using Volo.Abp.Application.Dtos;

namespace Socs.Cms.Research.ImageGallery.Dtos;

public class GalleryImageWithDetailsDto : EntityDto<Guid>
{
    public Guid GalleryId { get; set; }
    public string Description { get; set; }
    public Guid CoverImageMediaId { get; set; }
    public int LikeCount { get; set; }
    public int CommentCount { get; set; }
}