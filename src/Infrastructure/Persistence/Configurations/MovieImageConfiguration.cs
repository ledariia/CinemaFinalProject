using Domain.Movies;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class MovieImageConfiguration : IEntityTypeConfiguration<MovieImage>
{
    public void Configure(EntityTypeBuilder<MovieImage> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasConversion(x => x.Value, x => new MovieImageId(x));

        builder.Property(x => x.OriginalName)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(x => x.MovieId)
            .HasConversion(x => x.Value, x => new MovieId(x));

        builder.HasOne(x => x.Movie)
            .WithMany(x => x.Images)
            .HasForeignKey(x => x.MovieId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}