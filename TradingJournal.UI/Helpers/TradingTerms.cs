namespace TradingJournal.UI.Helpers;

// Bir trading teriminin sade açıklaması ve sayısal örneği.
public record TradingTerm(string Name, string Description, string Example);

// Terim açıklamaları tek yerde durur: hem Panel kartlarının ipuçları
// hem de "Trading nedir?" penceresi aynı metinleri kullanır.
public static class TradingTerms
{
    // --- Panel kartlarındaki göstergeler ---

    public static TradingTerm NetProfit { get; } = new("Net kâr",
        "Kapanan tüm işlemlerin toplam sonucu. Komisyonlar düşülmüştür.",
        "+100 $, -50 $ ve +80 $ biten üç işlem → net kâr 130 $.");

    public static TradingTerm WinRate { get; } = new("Win rate (kazanma oranı)",
        "Kârla biten işlemlerin yüzdesi. Tek başına yetmez: az kazanan ama büyük kazanan biri de kârlı olabilir.",
        "10 işlemin 4'ü kârla bittiyse → win rate %40.");

    public static TradingTerm ProfitFactor { get; } = new("Profit factor",
        "Toplam kazancın toplam kayba oranı. 1'in üstü kâr, altı zarar demektir.",
        "300 $ kazanç, 150 $ kayıp → 300 / 150 = 2.");

    public static TradingTerm AverageR { get; } = new("Ortalama R",
        "R, bir işlemin sonucunun göze alınan riskin kaç katı olduğunu gösterir. Bu kart tüm işlemlerin ortalamasıdır.",
        "50 $ riske atıp 100 $ kazandıysan +2R, 50 $ kaybettiysen -1R.");

    public static TradingTerm Expectancy { get; } = new("Beklenti",
        "İşlem başına ortalama kazanç ya da kayıp: net kâr / işlem sayısı.",
        "20 işlemde toplam 400 $ net kâr → işlem başına 20 $.");

    public static TradingTerm MaxDrawdown { get; } = new("Max drawdown (en büyük düşüş)",
        "Hesabın ulaştığı en yüksek noktadan sonra yaşadığı en büyük erime. Küçük olması iyidir.",
        "Bakiye 1.200 $'a çıkıp 900 $'a indiyse → drawdown 300 $.");

    // --- Trading bilmeyen biri için temel kavramlar ---

    public static IReadOnlyList<TradingTerm> Basics { get; } =
    [
        new("Trading",
            "Döviz, altın, petrol ya da kripto gibi bir varlığı alıp satarak fiyat farkından kazanmaya çalışmaktır.",
            "100 liraya aldığın bir şeyi 110 liraya satarsan 10 lira kazanırsın; 95'e satarsan 5 lira kaybedersin."),
        new("Trader",
            "Bu alım satımı düzenli yapan kişidir. Kendi parasıyla ya da bir kurum adına çalışabilir.",
            "Bankaların hazine bölümünde döviz alıp satan çalışanlar da trader'dır."),
        new("Trading journal (işlem günlüğü)",
            "Her işlemin nedeninin ve sonucunun yazıldığı defterdir. Amaç, tekrar eden hataları görmektir.",
            "\"Cuma günleri açtığım işlemlerin çoğu zararla bitiyor\" gibi bir örüntü ancak kayıtla fark edilir."),
        new("Long ve Short",
            "Long: fiyat yükselir beklentisiyle açılan işlem. Short: fiyat düşer beklentisiyle açılan işlem.",
            "Long açtın, fiyat düştü → zarar. Short açtın, fiyat düştü → kâr."),
        new("Stop loss ve take profit",
            "Stop loss: zararı sınırlamak için önceden belirlenen çıkış fiyatı. Take profit: kârın alınacağı hedef fiyat.",
            "100'den aldın, stop 95, hedef 110 → riskin 5, hedefin 10 birim."),
        new("Lot",
            "İşlemin büyüklüğüdür. Lot büyüdükçe aynı fiyat hareketi daha çok kazandırır ya da kaybettirir.",
            "EURUSD'de 1 lot 100.000 euro, 0,01 lot 1.000 euro demektir.")
    ];

    public static IReadOnlyList<TradingTerm> Indicators { get; } =
        [NetProfit, WinRate, ProfitFactor, AverageR, Expectancy, MaxDrawdown];
}
