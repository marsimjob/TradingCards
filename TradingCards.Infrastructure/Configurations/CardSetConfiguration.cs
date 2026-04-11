using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TradingCards.Domain.Entities.CardSets;

namespace TradingCards.Infrastructure.Configurations;

public class CardSetConfiguration : IEntityTypeConfiguration<CardSet>
{
    public void Configure(EntityTypeBuilder<CardSet> builder)
    {
        builder.HasKey(cs => cs.Id);

        builder.Property(cs => cs.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(cs => cs.ReleaseDate).IsRequired();

        // One CardSet has many Cards
        builder.HasMany(cs => cs.Cards)
            .WithOne()
            .HasForeignKey("CardSetId");
    }
}
