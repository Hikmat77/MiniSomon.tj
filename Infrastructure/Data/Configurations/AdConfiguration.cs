using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class AdConfiguration : IEntityTypeConfiguration<Ad>
{
    public void Configure(EntityTypeBuilder<Ad> builder)
    {
        builder.ToTable("ads");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id");
        builder.Property(x => x.Title)
            .HasColumnName("title")
            .HasMaxLength(150)
            .IsRequired();
        builder.Property(x => x.Description)
            .HasColumnName("description")
            .HasColumnType("text")
            .IsRequired();
        builder.Property(x => x.Price)
            .HasColumnName("price")
            .HasColumnType("numeric(12,2)");
        builder.Property(x => x.Location)
            .HasColumnName("location")
            .HasMaxLength(100)
            .IsRequired();
        builder.Property(x => x.ImageUrl)
            .HasColumnName("imageurl")
            .HasColumnType("text");
        builder.Property(x => x.ViewsCount)
            .HasColumnName("viewscount")
            .HasDefaultValue(0);
        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasMaxLength(20)
            .IsRequired();
        builder.Property(x => x.UserId)
            .HasColumnName("userid");
        builder.Property(x => x.CategoryId)
            .HasColumnName("categoryid");
        builder.Property(x => x.CreatedAt)
            .HasColumnName("createdat")
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.HasOne(x => x.User)
            .WithMany(x => x.Ads)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Category)
            .WithMany(x => x.Ads)
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
