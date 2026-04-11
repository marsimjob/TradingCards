using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TradingCards.Domain.Entities.BoosterPacks;

namespace TradingCards.Infrastructure.Configurations;

public class BoosterPackConfiguration : IEntityTypeConfiguration<BoosterPack>
{
    public void Configure(EntityTypeBuilder<BoosterPack> builder)
    {
        builder.HasKey(bp => bp.Id);

        builder.Property(bp => bp.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(bp => bp.IsOpened).IsRequired();

        // Relationships
        builder.HasOne(bp => bp.CardSet)
            .WithMany()
            .HasForeignKey("CardSetId");

        builder.HasMany(bp => bp.Cards)
            .WithMany();

        // Money value object
        builder.OwnsOne(bp => bp.Price, price =>
        {
            price.Property(p => p.Amount).HasColumnName("Price").HasPrecision(18, 2);
            price.Property(p => p.Currency).HasColumnName("Currency").HasMaxLength(3);
        });
    }
}