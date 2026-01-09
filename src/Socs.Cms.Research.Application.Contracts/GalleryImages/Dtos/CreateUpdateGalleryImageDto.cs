using System;
using System.ComponentModel.DataAnnotations;
using JetBrains.Annotations;
using Socs.Cms.Research.Gallery;

namespace Socs.Cms.Research.ImageGallery.Dtos;

public class CreateUpdateGalleryImageDto
{
    [Required]
    public Guid GalleryId { get; set; }
    
    [NotNull]
    [StringLength(GalleryImageConsts.MaxDescriptionLength)]
    public string Description { get; set; }

    public Guid CoverImageMediaId { get; set; }
}