using Microsoft.EntityFrameworkCore;
using Socs.Cms.Research.Gallery;
using Volo.Abp.BackgroundJobs.EntityFrameworkCore;
using Volo.Abp.BlobStoring.Database.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore.Modeling;
using Volo.Abp.FeatureManagement.EntityFrameworkCore;
using Volo.Abp.Identity;
using Volo.Abp.Identity.EntityFrameworkCore;
using Volo.Abp.PermissionManagement.EntityFrameworkCore;
using Volo.Abp.SettingManagement.EntityFrameworkCore;
using Volo.Abp.OpenIddict.EntityFrameworkCore;
using Volo.Abp.LanguageManagement.EntityFrameworkCore;
using Volo.Abp.TextTemplateManagement.EntityFrameworkCore;
using Volo.CmsKit.Blogs;
using Volo.CmsKit.Comments;
using Volo.Saas.EntityFrameworkCore;
using Volo.Saas.Editions;
using Volo.Saas.Tenants;
using Volo.CmsKit.EntityFrameworkCore;
using Volo.CmsKit.Faqs;
using Volo.CmsKit.GlobalResources;
using Volo.CmsKit.MarkedItems;
using Volo.CmsKit.MediaDescriptors;
using Volo.CmsKit.Menus;
using Volo.CmsKit.Newsletters;
using Volo.CmsKit.Pages;
using Volo.CmsKit.Polls;
using Volo.CmsKit.Ratings;
using Volo.CmsKit.Reactions;
using Volo.CmsKit.Tags;
using Volo.CmsKit.UrlShorting;
using Volo.CmsKit.Users;

namespace Socs.Cms.Research.EntityFrameworkCore;

[ReplaceDbContext(typeof(IIdentityProDbContext))]
[ReplaceDbContext(typeof(ISaasDbContext))]
[ReplaceDbContext(typeof(ICmsKitDbContext))]
[ReplaceDbContext(typeof(ICmsKitProDbContext))]
[ConnectionStringName("Default")]
public class ResearchDbContext :
    AbpDbContext<ResearchDbContext>,
    ISaasDbContext,
    IIdentityProDbContext,
    ICmsKitDbContext,
    ICmsKitProDbContext
{
    /* Add DbSet properties for your Aggregate Roots / Entities here. */


    #region Entities from the modules

    /* Notice: We only implemented IIdentityProDbContext and ISaasDbContext
     * and replaced them for this DbContext. This allows you to perform JOIN
     * queries for the entities of these modules over the repositories easily. You
     * typically don't need that for other modules. But, if you need, you can
     * implement the DbContext interface of the needed module and use ReplaceDbContext
     * attribute just like IIdentityProDbContext and ISaasDbContext.
     *
     * More info: Replacing a DbContext of a module ensures that the related module
     * uses this DbContext on runtime. Otherwise, it will use its own DbContext class.
     */

    // Identity
    public DbSet<IdentityUser> Users { get; set; }
    public DbSet<IdentityRole> Roles { get; set; }
    public DbSet<IdentityClaimType> ClaimTypes { get; set; }
    public DbSet<OrganizationUnit> OrganizationUnits { get; set; }
    public DbSet<IdentitySecurityLog> SecurityLogs { get; set; }
    public DbSet<IdentityLinkUser> LinkUsers { get; set; }
    public DbSet<IdentityUserDelegation> UserDelegations { get; set; }
    public DbSet<IdentitySession> Sessions { get; set; }

    // SaaS
    public DbSet<Tenant> Tenants { get; set; }
    public DbSet<Edition> Editions { get; set; }
    public DbSet<TenantConnectionString> TenantConnectionStrings { get; set; }
    
    // Replace existing Cms kit entities
    public DbSet<Comment> Comments { get; }
    public DbSet<CmsUser> User { get; }
    public DbSet<UserReaction> Reactions { get; }
    public DbSet<Rating> Ratings { get; }
    public DbSet<Tag> Tags { get; }
    public DbSet<EntityTag> EntityTags { get; }
    public DbSet<Page> Pages { get; }
    public DbSet<Blog> Blogs { get; }
    public DbSet<BlogPost> BlogPosts { get; }
    public DbSet<BlogFeature> BlogFeatures { get; }
    public DbSet<MediaDescriptor> MediaDescriptors { get; }
    public DbSet<MenuItem> MenuItems { get; }
    public DbSet<GlobalResource> GlobalResources { get; }
    public DbSet<UserMarkedItem> UserMarkedItems { get; }
    public DbSet<NewsletterRecord> NewsletterRecords { get; set; }
    public DbSet<NewsletterPreference> NewsletterPreferences { get; set; }
    public DbSet<ShortenedUrl> ShortenedUrls { get; set; }
    public DbSet<Poll> Polls { get; set; }
    public DbSet<PollUserVote> PollUserVotes { get; set; }
    public DbSet<PollOption> PollOptions { get; set; }
    public DbSet<FaqQuestion> FaqQuestions { get; set; }
    public DbSet<FaqSection> FaqSections { get; set; }
    
    // Custom Cms Entities
    public DbSet<Gallery.Gallery> Galleries { get; set; }
    public DbSet<Gallery.GalleryImage> GalleryImages { get; set; }
    
    // Custom Fixtures Entities
    public DbSet<Fixture.Fixture> Fixtures { get; set; }

    #endregion

    public ResearchDbContext(DbContextOptions<ResearchDbContext> options)
        : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        /* Include modules to your migration db context */

        builder.ConfigurePermissionManagement();
        builder.ConfigureSettingManagement();
        builder.ConfigureBackgroundJobs();
        builder.ConfigureFeatureManagement();
        builder.ConfigureIdentityPro();
        builder.ConfigureOpenIddictPro();
        builder.ConfigureLanguageManagement();
        builder.ConfigureSaas();
        builder.ConfigureTextTemplateManagement();
        builder.ConfigureCmsKit();
        builder.ConfigureCmsKitPro();
        builder.ConfigureBlobStoring();
        
        /* Configure your own tables/entities inside here */

        builder.Entity<Gallery.Gallery>(b =>
        {
            b.ToTable(GalleryConsts.DbTablePrefix + "Galleries",
                GalleryConsts.DbSchema);

            b.Property(x => x.Title).IsRequired();
            b.Property(x => x.Description).IsRequired().HasMaxLength(GalleryConsts.MaxDescriptionLength);
            
            b.HasMany(x => x.Images)
                .WithOne(x => x.Gallery)
                .HasForeignKey(x => x.GalleryId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
            
            b.ConfigureByConvention();
        });
        
        builder.Entity<Gallery.GalleryImage>(b =>
        {
            b.ToTable(GalleryImageConsts.DbTablePrefix + "Images",
                GalleryImageConsts.DbSchema);
            b.Property(x => x.Description).HasMaxLength(GalleryImageConsts.MaxDescriptionLength);
            b.HasIndex(x => x.GalleryId);
            b.ConfigureByConvention();
        });

        builder.Entity<Fixture.Fixture>(b =>
        {
            b.ToTable("Fixtures");
            b.Property(x => x.Name).IsRequired().HasMaxLength(Fixture.FixtureConsts.MaxTitleLength);
            b.ConfigureByConvention();
        });
    }
}
