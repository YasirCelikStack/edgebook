using TradingJournal.Core.Entities;
using TradingJournal.Core.Enums;
using TradingJournal.Services.Risk;

namespace TradingJournal.Tests;

// Prop firm kuralları: 10.000 $ hesap, günlük %5 (500 $) ve toplam %10 (1.000 $) kayıp sınırı.
public class RiskRuleTests
{
    private static readonly DateTime Today = TestData.Day.AddHours(8);

    [Theory]
    [InlineData(-300, false, false)]   // %60: sorun yok
    [InlineData(-400, true, false)]    // %80: uyarı
    [InlineData(-500, false, true)]    // %100: ihlal
    public void GunlukKayip_UyariVeIhlalSinirlari(int pnl, bool warning, bool violated)
    {
        RiskCheckResult result = new DailyLossRule(5).Check(TestData.Account(), [TestData.ClosedWith(pnl, TestData.Day)], Today);

        Assert.Equal(500m, result.LimitAmount);
        Assert.Equal(warning, result.IsWarning);
        Assert.Equal(violated, result.IsViolated);
    }

    [Fact]
    public void GunlukKayip_DunkuZarariSaymaz()
    {
        RiskCheckResult result = new DailyLossRule(5).Check(
            TestData.Account(), [TestData.ClosedWith(-450, TestData.Day.AddDays(-1))], Today);

        Assert.Equal(0m, result.CurrentLoss);
    }

    [Fact]
    public void MaxDrawdown_SonradanToparlansaBile_EnDipNoktayiHatirlar()
    {
        Trade[] trades =
        [
            TestData.ClosedWith(-700, TestData.Day.AddDays(-2)),
            TestData.ClosedWith(-400, TestData.Day.AddDays(-1)),   // en dip: -1.100 $
            TestData.ClosedWith(900, TestData.Day)
        ];
        RiskCheckResult result = new MaxDrawdownRule(10).Check(TestData.Account(), trades, Today);

        Assert.Equal(1100m, result.CurrentLoss);
        Assert.True(result.IsViolated);
    }

    [Fact]
    public void RiskService_SadeceAktifKurallariKontrolEder()
    {
        Account account = TestData.Account();
        account.Rules.Add(new AccountRule { RuleType = RiskRuleType.DailyLoss, LimitPercent = 5 });
        account.Rules.Add(new AccountRule { RuleType = RiskRuleType.MaxDrawdown, LimitPercent = 10, IsActive = false });

        List<RiskCheckResult> results = new RiskService().CheckAccount(account, [], Today);

        Assert.Single(results);
        Assert.IsType<DailyLossRule>(RiskService.CreateRule(account.Rules.First()));
    }
}
