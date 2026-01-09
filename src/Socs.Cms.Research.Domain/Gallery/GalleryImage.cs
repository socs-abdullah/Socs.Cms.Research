using System;
using JetBrains.Annotations;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace Socs.Cms.Research.Gallery;

public class GalleryImage : CreationAuditedEntity<Guid>
{
    public Guid GalleryId { get; set; }
    public virtual Research.Gallery.Gallery Gallery { get; set; }
    public string Description { get; set; }
    public Guid CoverImageMediaId { get; set; }

    protected GalleryImage()
    {
    }

    public GalleryImage(Guid id, Guid galleryId, Guid coverImageMediaId, [NotNull] string description) : base(id)
    {
        GalleryId = galleryId;
        CoverImageMediaId = coverImageMediaId;
        Description = Check.NotNullOrWhiteSpace(description, nameof(Description), maxLength: GalleryImageConsts.MaxDescriptionLength);
    }
}