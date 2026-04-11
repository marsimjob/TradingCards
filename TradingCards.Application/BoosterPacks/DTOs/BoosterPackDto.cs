namespace TradingCards.Application.BoosterPacks.DTOs
{
    public record BoosterPackDto(
        Guid Id,
        string Name,
        string CardSetName,
        int CardCount,
        decimal Price,
        string Currency,
        bool IsOpened);
}
