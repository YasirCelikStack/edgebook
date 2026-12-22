using TradingJournal.Core.Entities;
using TradingJournal.Core.Enums;
using TradingJournal.Services.Import;

namespace TradingJournal.Tests;

// Chart Vault'tan aktarımda net sonuç her zaman R × risk tutarı olmalı.
// v1.0.5'te düzeltilen hata: USOIL işlemi yaklaşık 53 $ yerine 2.295 $ görünüyordu. Bu testler hatanın geri gelmesini engeller.
public class JournalImportTests
{
    [Theory]
    [InlineData("USOIL", 58.00, 55.85)]
    [InlineData("XAUUSD", 4100.0, 4080.0)]
    [InlineData("NAS100", 25000.0, 24900.0)]
    [InlineData("EURUSD", 1.1600, 1.1550)]
    public void NetSonuc_RCarpiRiskeEsittir(string symbol, double entry, double stop)
    {
        (decimal pipSize, decimal pipValue) = JournalImportService.ForexSpecFor(symbol);
        var instrument = new Instrument { Symbol = symbol, PipSize = pipSize, PipValuePerLot = pipValue };
        var item = new ImportedTrade
        {
            ExternalId = "test:1", Symbol = symbol, Direction = TradeDirection.Long,
            EntryPrice = (decimal)entry, StopLoss = (decimal)stop,
            OpenTime = TestData.Day, CloseTime = TestData.Day.AddHours(1), IsClosed = true, ResultR = 1.07m
        };

        Trade trade = JournalImportService.CreateTrade(item, instrument, riskAmount: 50m);

        Assert.Equal(1.07m, Math.Round(trade.RMultiple!.Value, 2));
        Assert.InRange(trade.NetPnL!.Value, 53.4m, 53.6m);   // 1,07 × 50 $ = 53,50 $
    }

    [Fact]
    public void Petrol_ForexGibiDegil_KendiPipDegeriyleTaninir()
        => Assert.Equal((0.01m, 10m), JournalImportService.ForexSpecFor("USOIL"));
}
