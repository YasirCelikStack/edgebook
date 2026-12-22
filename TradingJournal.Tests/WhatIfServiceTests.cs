using TradingJournal.Core.Entities;
using TradingJournal.Services.Analytics;

namespace TradingJournal.Tests;

// "Bu hatayı yapmasaydım?" analizi. TestData.Day (1 Aralık 2026) salı günüdür.
public class WhatIfServiceTests
{
    private static readonly DateTime Friday = TestData.Day.AddDays(3);

    [Fact]
    public void DuygusalIslemlerCikarilinca_FarkHataninBedelidir()
    {
        Trade fomo = TestData.ClosedWith(-150, TestData.Day);
        fomo.Tags.Add(new Tag { Name = "FOMO" });
        Trade[] trades = [TestData.ClosedWith(400, TestData.Day), fomo];

        WhatIfResult result = Assert.Single(new WhatIfService([new EmotionalTradeMistake()]).Analyze(trades));

        Assert.Equal(1, result.RemovedTrades);
        Assert.Equal(250m, result.Actual.NetProfit);
        Assert.Equal(400m, result.Without.NetProfit);
        Assert.Equal(150m, result.Cost);
    }

    [Fact]
    public void HataliIslemlerKazandirdiysa_BedelNegatifCikar()
    {
        Trade fomo = TestData.ClosedWith(80, TestData.Day);
        fomo.Tags.Add(new Tag { Name = "FOMO" });

        Assert.Equal(-80m, new WhatIfService([new EmotionalTradeMistake()]).Analyze([fomo])[0].Cost);
    }

    [Fact]
    public void KuralCigneyenIslemler_Bulunur()
    {
        Trade broken = TestData.ClosedWith(-60, TestData.Day);
        broken.RuleChecks.Add(new TradeRuleCheck { IsMet = false });
        Trade followed = TestData.ClosedWith(-40, TestData.Day);
        followed.RuleChecks.Add(new TradeRuleCheck { IsMet = true });

        MistakeTrades? found = new BrokenRuleMistake().Find([broken, followed]);

        Assert.Same(broken, Assert.Single(found!.Trades));
    }

    [Fact]
    public void EnZayifGun_ToplamdaEnCokKaybettirenGundur()
    {
        List<Trade> trades = Enumerable.Range(0, 5).Select(_ => TestData.ClosedWith(-20, Friday))
            .Concat(Enumerable.Range(0, 5).Select(_ => TestData.ClosedWith(30, TestData.Day))).ToList();

        MistakeTrades? found = new WeakestDayMistake().Find(trades);

        Assert.Equal("Cuma günleri işlem açmasaydın", found!.Title);
        Assert.Equal(5, found.Trades.Count);
    }

    [Fact]
    public void AzIslemliGrupVeyaKaybettirmeyenGrup_HataSayilmaz()
    {
        Assert.Null(new WeakestDayMistake().Find([TestData.ClosedWith(-500, Friday)]));
        Assert.Null(new WeakestDayMistake().Find(Enumerable.Range(0, 6).Select(_ => TestData.ClosedWith(10, Friday)).ToList()));
    }
}
