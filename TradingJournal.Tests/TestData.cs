using TradingJournal.Core.Entities;
using TradingJournal.Core.Enums;

namespace TradingJournal.Tests;

// Testlerde tekrar eden nesne kurulumları tek yerde.
internal static class TestData
{
    public static readonly DateTime Day = new(2026, 12, 1, 10, 0, 0);

    // EURUSD, 1 lot: 1 pip = 0,0001 = 10 $. Giriş 1,1000, stop 50 pip uzakta → risk 500 $.
    public static ForexTrade Forex(TradeDirection direction = TradeDirection.Long, decimal commission = 0) => new()
    {
        Direction = direction,
        OpenTime = Day,
        EntryPrice = 1.1000m,
        StopLoss = direction == TradeDirection.Long ? 1.0950m : 1.1050m,
        LotSize = 1m,
        PipSize = 0.0001m,
        PipValuePerLot = 10m,
        Commission = commission
    };

    // Net sonucu istenen tutar olan kapanmış işlem. 1 birim fiyat hareketi = 1 $.
    public static Trade ClosedWith(decimal pnl, DateTime closeTime)
    {
        var trade = new CryptoTrade
        {
            Direction = TradeDirection.Long,
            OpenTime = closeTime.AddHours(-1),
            EntryPrice = 100_000m,
            StopLoss = 99_900m,
            Quantity = 1m
        };
        trade.Close(100_000m + pnl, closeTime);
        return trade;
    }

    public static Account Account(decimal balance = 10_000m) => new() { Name = "Test", InitialBalance = balance };
}
