using TradingJournal.Core.Entities;
using TradingJournal.Core.Enums;
using TradingJournal.Services.Demo;

namespace TradingJournal.Tests;

// Örnek veri hangi gün oluşturulursa oluşturulsun sunuma uygun, dengeli bir tablo vermeli.
public class DemoDataTests
{
    [Theory]
    [InlineData("2026-12-22")]
    [InlineData("2026-12-31")]   // sunum günü
    [InlineData("2027-03-15")]
    [InlineData("2027-07-04")]
    public void OrnekVeri_HerTarihteDengelidir(string date)
    {
        DateTime now = DateTime.Parse(date, System.Globalization.CultureInfo.InvariantCulture).AddHours(10);
        Account account = TestData.Account(100_000m);

        List<Trade> trades = DemoDataGenerator.BuildBalancedTrades(account, Instruments(), Strategies(), Tags(), 180, now);

        Assert.Equal(180, trades.Count);
        Assert.True(DemoDataGenerator.IsBalanced(trades, account.InitialBalance, now));
    }

    private static Dictionary<string, Instrument> Instruments() => new()
    {
        ["EURUSD"] = new() { Symbol = "EURUSD" },
        ["GBPUSD"] = new() { Symbol = "GBPUSD" },
        ["USDJPY"] = new() { Symbol = "USDJPY", PipSize = 0.01m },
        ["XAUUSD"] = new() { Symbol = "XAUUSD", PipSize = 0.1m },
        ["BTCUSDT"] = new() { Symbol = "BTCUSDT", Type = InstrumentType.Crypto },
        ["ETHUSDT"] = new() { Symbol = "ETHUSDT", Type = InstrumentType.Crypto }
    };

    private static Dictionary<string, Strategy> Strategies()
        => new[] { "London Sweep + FVG", "NY Breaker Block", "Asya Range Kırılımı", "Trend Devamı" }
            .ToDictionary(n => n, n => new Strategy
            {
                Name = n,
                Rules = DemoDataGenerator.ChecklistRules.Select(text => new StrategyRule { Text = text }).ToList()
            });

    private static Dictionary<string, Tag> Tags()
        => new[] { "A+ Setup", "FOMO", "Revenge", "Haber Günü", "Erken Çıkış" }
            .ToDictionary(n => n, n => new Tag { Name = n });
}
