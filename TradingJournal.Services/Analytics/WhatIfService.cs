using TradingJournal.Core.Entities;
using TradingJournal.Services.Statistics;

namespace TradingJournal.Services.Analytics;

// Bir hatanın bedeli: gerçek sonuç ile o işlemler hiç açılmasaydı çıkacak sonuç.
public record WhatIfResult(string Title, int RemovedTrades, TradeStatistics Actual, TradeStatistics Without)
{
    // Pozitifse hata para kaybettirmiştir; negatifse o işlemler aslında kazandırmıştır.
    public decimal Cost => Without.NetProfit - Actual.NetProfit;
}

// "Bu hatayı yapmasaydım?" analizi: hataya giren işlemleri çıkarıp istatistikleri yeniden hesaplar.
// Yalnızca geçmişe bakar; hata düzeltilirse gelecekte aynı kazancın geleceği anlamına gelmez.
public class WhatIfService
{
    private readonly IStatisticsService _statistics;
    private readonly IReadOnlyList<ITradingMistake> _mistakes;

    public WhatIfService(IReadOnlyList<ITradingMistake>? mistakes = null, IStatisticsService? statistics = null)
    {
        _mistakes = mistakes ??
        [
            new EmotionalTradeMistake(),
            new BrokenRuleMistake(),
            new WeakestDayMistake(),
            new WeakestSessionMistake()
        ];
        _statistics = statistics ?? new StatisticsService();
    }

    // Bedeli en yüksek hata en üstte.
    public List<WhatIfResult> Analyze(IEnumerable<Trade> trades)
    {
        List<Trade> closed = trades.Where(t => t.IsClosed).ToList();
        TradeStatistics actual = _statistics.Calculate(closed);

        var results = new List<WhatIfResult>();
        foreach (ITradingMistake mistake in _mistakes)
        {
            if (mistake.Find(closed) is not MistakeTrades found) continue;
            var removed = found.Trades.ToHashSet();
            TradeStatistics without = _statistics.Calculate(closed.Where(t => !removed.Contains(t)));
            results.Add(new WhatIfResult(found.Title, found.Trades.Count, actual, without));
        }
        return results.OrderByDescending(r => r.Cost).ToList();
    }
}
