using System.Globalization;
using TradingJournal.Core.Entities;
using TradingJournal.Core.Enums;
using TradingJournal.Services.Statistics;

namespace TradingJournal.Services.Analytics;

// Bir hataya giren işlemler ve arayüzde gösterilecek cümle ("Cuma günleri işlem açmasaydın").
public record MistakeTrades(string Title, List<Trade> Trades);

// "Bu hatayı yapmasaydım?" analizinde incelenen tek bir hata türü.
// Yeni bir hata eklemek için bu arayüzü uygulayan bir sınıf yazıp WhatIfService'in listesine eklemek yeterlidir.
public interface ITradingMistake
{
    // Hataya giren kapanmış işlemleri bulur; böyle bir hata yoksa null döner.
    MistakeTrades? Find(IReadOnlyList<Trade> closedTrades);
}

// FOMO (fırsatı kaçırma korkusu) ya da intikam etiketli işlemler.
public class EmotionalTradeMistake : ITradingMistake
{
    private static readonly HashSet<string> EmotionalTags = new(StringComparer.OrdinalIgnoreCase) { "FOMO", "Revenge", "Intikam", "İntikam" };

    public MistakeTrades? Find(IReadOnlyList<Trade> closedTrades)
    {
        List<Trade> trades = closedTrades.Where(t => t.Tags.Any(tag => EmotionalTags.Contains(tag.Name))).ToList();
        return trades.Count == 0 ? null : new MistakeTrades("FOMO / intikam işlemi açmasaydın", trades);
    }
}

// Stratejinin kontrol listesindeki en az bir kurala uyulmayan işlemler.
public class BrokenRuleMistake : ITradingMistake
{
    public MistakeTrades? Find(IReadOnlyList<Trade> closedTrades)
    {
        List<Trade> trades = closedTrades.Where(t => t.Compliance == RuleCompliance.Broken).ToList();
        return trades.Count == 0 ? null : new MistakeTrades("Kurallarını hiç çiğnemeseydin", trades);
    }
}

// İşlemleri gruplara ayırıp toplamda en çok kaybettiren grubu bulan hataların ortak atası (Template Method).
// Alt sınıf yalnızca neye göre gruplanacağını ve grubun nasıl anlatılacağını söyler.
public abstract class WeakestGroupMistake<TKey> : ITradingMistake where TKey : notnull
{
    // Birkaç işlemden sonuç çıkarmamak için grupta en az bu kadar işlem olmalı.
    private const int MinTrades = 5;

    protected abstract TKey KeyOf(Trade trade);
    protected abstract string Describe(TKey key);

    public MistakeTrades? Find(IReadOnlyList<Trade> closedTrades)
    {
        IGrouping<TKey, Trade>? weakest = closedTrades
            .GroupBy(KeyOf)
            .Where(g => g.Count() >= MinTrades && NetOf(g) < 0)
            .MinBy(NetOf);
        return weakest is null ? null : new MistakeTrades(Describe(weakest.Key), weakest.ToList());
    }

    private static decimal NetOf(IEnumerable<Trade> trades) => trades.Sum(t => t.NetPnL ?? 0);
}

public class WeakestDayMistake : WeakestGroupMistake<DayOfWeek>
{
    protected override DayOfWeek KeyOf(Trade trade) => trade.OpenTime.DayOfWeek;

    protected override string Describe(DayOfWeek day)
        => $"{CultureInfo.GetCultureInfo("tr-TR").DateTimeFormat.GetDayName(day)} günleri işlem açmasaydın";
}

public class WeakestSessionMistake : WeakestGroupMistake<TradingSession>
{
    protected override TradingSession KeyOf(Trade trade) => SessionClassifier.GetSession(trade.OpenTime);

    protected override string Describe(TradingSession session) => session == TradingSession.OffHours
        ? "Seans dışında işlem açmasaydın"
        : $"{session.ToTurkish()} seansında işlem açmasaydın";
}
