using TradingJournal.Core.Entities;
using TradingJournal.Core.Enums;
using TradingJournal.Core.Exceptions;

namespace TradingJournal.Tests;

// Kâr/zarar ve R hesabı: aynı NetPnL özelliği forex ve kriptoda farklı formülle çalışır (çok biçimlilik).
public class TradeTests
{
    [Fact]
    public void ForexLong_FiyatYukselince_KarEder()
    {
        ForexTrade trade = TestData.Forex();
        trade.Close(1.1100m, TestData.Day.AddHours(2));   // +100 pip × 10 $ × 1 lot

        Assert.Equal(1000m, trade.NetPnL);
        Assert.Equal(2m, trade.RMultiple);                // 1000 $ kazanç / 500 $ risk
    }

    [Fact]
    public void ForexShort_FiyatYukselince_ZararEder()
    {
        ForexTrade trade = TestData.Forex(TradeDirection.Short);
        trade.Close(1.1050m, TestData.Day.AddHours(2));   // stop oldu

        Assert.Equal(-500m, trade.NetPnL);
        Assert.Equal(-1m, trade.RMultiple);
    }

    [Fact]
    public void Kripto_MiktarIleHesaplanir()
    {
        Trade trade = new CryptoTrade
        {
            Direction = TradeDirection.Long, OpenTime = TestData.Day,
            EntryPrice = 60_000m, StopLoss = 59_000m, Quantity = 0.5m, Leverage = 10
        };
        trade.Close(62_000m, TestData.Day.AddHours(1));

        Assert.Equal(1000m, trade.NetPnL);                // 2000 $ hareket × 0,5 (kaldıraç sonucu değiştirmez)
        Assert.Equal(2m, trade.RMultiple);
    }

    [Fact]
    public void Komisyon_NetKardanDusulur()
    {
        ForexTrade trade = TestData.Forex(commission: 7m);
        trade.Close(1.1100m, TestData.Day.AddHours(2));

        Assert.Equal(993m, trade.NetPnL);
    }

    [Fact]
    public void AcikIslemin_SonucuYoktur()
    {
        ForexTrade trade = TestData.Forex();

        Assert.False(trade.IsClosed);
        Assert.Null(trade.NetPnL);
        Assert.Null(trade.RMultiple);
    }

    // --- Kapsülleme: geçersiz değer nesneye hiç giremez ---

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void GirisFiyati_SifirVeyaNegatifOlamaz(int price)
        => Assert.Throws<DomainException>(() => TestData.Forex().EntryPrice = price);

    [Fact]
    public void KapanmisIslem_TekrarKapatilamaz()
    {
        ForexTrade trade = TestData.Forex();
        trade.Close(1.1100m, TestData.Day.AddHours(2));

        Assert.Throws<DomainException>(() => trade.Close(1.1200m, TestData.Day.AddHours(3)));
        Assert.Equal(1.1100m, trade.ExitPrice);           // ilk kapanış bozulmadı
    }

    [Fact]
    public void Kapanis_AcilistanOnceOlamaz()
        => Assert.Throws<DomainException>(() => TestData.Forex().Close(1.1100m, TestData.Day.AddMinutes(-1)));
}
