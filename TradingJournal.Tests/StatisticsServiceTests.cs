using TradingJournal.Core.Entities;
using TradingJournal.Services.Statistics;

namespace TradingJournal.Tests;

// Paneldeki KPI kartlarının arkasındaki hesaplar.
public class StatisticsServiceTests
{
    private readonly StatisticsService _service = new();

    // Sonuçları sırayla birer saat arayla kapanan işlemlere çevirir.
    private static List<Trade> Trades(params decimal[] results)
        => results.Select((r, i) => TestData.ClosedWith(r, TestData.Day.AddHours(i))).ToList();

    [Fact]
    public void TemelGostergeler_DogruHesaplanir()
    {
        TradeStatistics s = _service.Calculate(Trades(200, 100, -50, -100));

        Assert.Equal(150m, s.NetProfit);
        Assert.Equal(50m, s.WinRate);          // 4 işlemin 2'si
        Assert.Equal(2m, s.ProfitFactor);      // 300 / 150
        Assert.Equal(37.5m, s.Expectancy);     // 150 / 4
        Assert.Equal(0.38m, s.AverageR);       // her işlemde risk 100 $ → 0,375, iki basamağa yuvarlanır
    }

    [Fact]
    public void MaxDrawdown_ZirvedenDibeEnBuyukDususu_Bulur()
        => Assert.Equal(120m, _service.Calculate(Trades(100, 50, -80, -40, 30)).MaxDrawdown);   // zirve 150, dip 30

    [Fact]
    public void KayipYoksa_ProfitFactorTanimsizdir()
        => Assert.Null(_service.Calculate(Trades(100, 50)).ProfitFactor);

    [Fact]
    public void IslemYoksa_HataVermez()
        => Assert.Equal(0, _service.Calculate([]).TotalTrades);

    [Fact]
    public void AcikIslemler_IstatistigeGirmez()
    {
        List<Trade> trades = Trades(100);
        trades.Add(TestData.Forex());

        Assert.Equal(1, _service.Calculate(trades).TotalTrades);
    }

    [Fact]
    public void EquityCurve_BakiyeyiSiraylaIlerletir()
        => Assert.Equal(new[] { 1100m, 1050m, 1250m },
            _service.BuildEquityCurve(1000m, Trades(100, -50, 200)).Select(p => p.Balance));
}
