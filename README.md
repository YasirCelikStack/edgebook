<p align="center"><img src="docs/logo-512.png" width="112" alt="EdgeBook logosu"></p>

<h1 align="center">EdgeBook</h1>

Trader'ların işlemlerini kaydedip performanslarını analiz ettiği, yapay zeka destekli masaüstü trading journal uygulaması.

> Fırat Üniversitesi Nesne Tabanlı Programlama dersi dönem projesi olarak geliştirilmiştir. Ticari bir ürün değildir.

### ⬇️ [EdgeBook'u indir (Windows, kurulum dosyası)](https://github.com/YasirCelikStack/edgebook/releases/latest/download/EdgeBookApp-win-Setup.exe)

İndirdiğiniz `EdgeBookApp-win-Setup.exe` dosyasını çalıştırmanız yeterli. Uygulama kendini otomatik günceller. Ayrıntılar aşağıdaki [İndir](#i̇ndir) bölümünde.

> [!IMPORTANT]
> **"Windows bilgisayarınızı korudu" uyarısı çıkarsa:** Pencerede **Ek bilgi**'ye, ardından **Yine de çalıştır**'a tıklayın.
>
> Bu uyarı EdgeBook'ta bir sorun olduğu anlamına gelmez. Windows SmartScreen, ücretli bir kod imzalama sertifikasıyla imzalanmamış ve henüz az kişinin indirdiği programlarda bu uyarıyı gösterir. EdgeBook bir öğrenci projesidir ve imzasızdır. Kaynak kodun tamamı bu repoda açıktır; kurulum dosyası bu repodaki koddan [release.ps1](release.ps1) betiğiyle üretilip [Releases](https://github.com/YasirCelikStack/edgebook/releases) sayfasına yüklenir. Dosyayı yalnızca bu sayfadan indirin.

## Ne işe yarar?

**Trading**, döviz, altın ya da kripto gibi bir varlığı alıp satarak fiyat farkından kazanmaya çalışmaktır; bunu düzenli yapan kişiye **trader** denir. Çok sayıda işlem yapan biri, hangi gün, hangi saatte ve hangi hatayla para kaybettiğini aklında tutamaz.

EdgeBook her işlemi grafiği ve notlarıyla kaydeder, kazandıran ve kaybettiren örüntüleri istatistikle gösterir, yapay zeka koçu da bunları yorumlar. Kısacası bir sporcunun antrenman günlüğünün trader için olanıdır. EdgeBook yatırım tavsiyesi vermez.

<!-- EKRAN GÖRÜNTÜLERİ: görselleri docs/screenshots klasörüne bu adlarla koyduktan sonra bu yorum satırlarını kaldırın.
## Ekran görüntüleri

| Panel | İşlemler |
|---|---|
| ![Panel](docs/screenshots/panel.png) | ![İşlemler](docs/screenshots/islemler.png) |
| **Analiz** | **Yapay zeka koçu** |
| ![Analiz](docs/screenshots/analiz.png) | ![Yapay zeka koçu](docs/screenshots/koc.png) |
-->

## İndir

**[Kurulum dosyasını indir](https://github.com/YasirCelikStack/edgebook/releases/latest/download/EdgeBookApp-win-Setup.exe)** (her zaman en son sürüm) ya da **[Releases](https://github.com/YasirCelikStack/edgebook/releases/latest)** sayfasından `EdgeBookApp-win-Setup.exe` dosyasını indirip çalıştırın. .NET kurmanıza gerek yoktur.

- Kurulumdan sonra EdgeBook, Başlat menüsünden açılır.
- **Güncellemeler otomatiktir:** Yeni sürüm yayınlanınca uygulama açılışta üstte bir şerit gösterir; "Şimdi güncelle"ye basınca yeni sürüm indirilir ve uygulama yeniden başlar. Sol alttaki sürüm yazısına tıklayarak da güncellemeleri denetleyebilirsiniz.
- Verileriniz (`%LocalAppData%\EdgeBook`) güncellemelerden ve kaldırmadan etkilenmez.
- İmzasız bir uygulama olduğu için Windows ilk kurulumda "Windows bilgisayarınızı korudu" uyarısı gösterebilir: **Ek bilgi → Yine de çalıştır** (açıklaması sayfanın başında).
- Yapay zeka koçu için ücretsiz bir Gemini anahtarı gerekir; uygulama içindeki **Yapay zeka koçu → Anahtar ayarla** penceresi adım adım anlatır.

## Teknolojiler

- C# / .NET 10, Windows Forms
- DevExpress WinForms bileşenleri
- SQLite + Entity Framework Core 10
- Google Gemini API (yapay zeka koçu)
- Supabase REST API (Chart Vault entegrasyonu)

## Proje yapısı

| Katman | Sorumluluk |
|---|---|
| `TradingJournal.Core` | Entity'ler (`Trade`, `ForexTrade`, `CryptoTrade`, `Account`...), arayüzler, doğrulama |
| `TradingJournal.Data` | EF Core `DbContext`, tablo eşlemeleri, generic repository, migration'lar |
| `TradingJournal.Services` | İş mantığı: istatistikler, analiz, risk kuralları, yapay zeka koçu, Chart Vault aktarımı, ekran görüntüleri, örnek veri |
| `TradingJournal.UI` | DevExpress ile Windows Forms arayüzü |
| `TradingJournal.Tests` | Birim testleri (xUnit) |

Bağımlılık yönü tek taraflıdır: **UI → Services → Data → Core**.

## Veritabanı

Tablolar: `Accounts`, `AccountRules`, `Instruments`, `Strategies`, `StrategyRules` (strateji kontrol listesi), `Tags`, `Trades`, `TradeTags` (çoka-çok ara tablo), `TradeRuleChecks` (işlem ↔ kural, bileşik anahtarlı ara tablo + "uyuldu mu" bilgisi), `TradeScreenshots`, `DailyNotes` (günlük plan / değerlendirme).

`ForexTrade` ve `CryptoTrade`, `Trades` tablosunda `TradeType` sütunuyla ayrılır (Table-Per-Hierarchy).

Veritabanı dosyası `%LocalAppData%\EdgeBook\edgebook.db` konumunda oluşturulur, repoya dahil edilmez.

## Kurulum

1. Visual Studio 2026 ve .NET 10 SDK
2. DevExpress WinForms bileşenleri
3. Reponun klonlanması ve derleme:

```powershell
git clone https://github.com/YasirCelikStack/edgebook.git
cd edgebook
dotnet build
```

4. Visual Studio'da `TradingJournal.UI` projesini başlangıç projesi yapıp çalıştırın (F5).

Uygulama ilk açılışta veritabanını kendisi oluşturur (`Database.Migrate()`), ayrıca komut çalıştırmaya gerek yoktur. Denemek için **Tanımlar → Örnek veri oluştur** ile örnek işlemler eklenebilir.

> `TradingJournal.UI.csproj` içindeki `DevExpressVersion` değeri, bilgisayarında kurulu DevExpress sürümüyle aynı olmalıdır.

### Testler

```powershell
dotnet test TradingJournal.Tests
```

Visual Studio'da **Test → Run All Tests** ile de çalışır. Testler kâr/zarar ve R hesabını, risk kurallarını, panel göstergelerini, hatalı girişlerin reddedilmesini ve Chart Vault aktarımındaki lot hesabını kontrol eder. Arayüze ve veritabanına ihtiyaç duymaz.

### İsteğe bağlı ayarlar

- **Yapay zeka koçu:** Uygulamada **Yapay zeka koçu → Anahtar ayarla** ile kendi ücretsiz Gemini anahtarınızı girin ([aistudio.google.com/apikey](https://aistudio.google.com/apikey)).
- **Chart Vault aktarımı:** `TradingJournal.UI/appsettings.Local.example.json` dosyasını `appsettings.Local.json` adıyla kopyalayıp doldurun. Bu dosya `.gitignore`'dadır.

API anahtarları, bağlantı bilgileri ve veritabanı dosyası repoya dahil edilmez.

## Arayüz

Koyu tema, solda menü, üstte hesap seçici ve "Yeni işlem" (Ctrl+N) düğmesi.

- **Panel:** KPI kartları (net kâr, win rate, profit factor, ortalama R, beklenti, max drawdown), equity curve, R dağılımı, seans performansı ve hesabın risk kuralı doluluk çubukları. Kartların üstüne gelince terim, örnekle birlikte sade bir dille açıklanır.
- **Trading nedir?:** Sol menüden açılan pencere; trading, Long/Short, stop loss ve lot gibi kavramları hiç bilmeyenler için anlatır. Açıklamalar `TradingTerms` sınıfında tek yerde durur.
- **İşlemler:** Sade işlem listesi ve sağda detay paneli: sonuç, risk/ödül çubuğu, detaylar, etiketler, notlar. **Chart ekran görüntüleri** dosyadan, sürükle-bırak ile veya **Ctrl+V** ile panodan eklenir. Görüntüler `%LocalAppData%\EdgeBook\screenshots` klasöründe saklanır.
- **Takvim:** Günlük net sonuç takvimi ve haftalık toplamlar. Bir güne tıklayınca o günün işlemleri listelenir.
- **Analiz:** DevExpress `PivotGridControl` ile çapraz tablolar. Hazır analizler: Seans × Yön, Sembol × Seans × Yön (ör. "Asya'da EURUSD Long işlemlerin başarı oranı"), Killzone, Gün × Saat, İşlemde kalma süresi, Risk büyüklüğü, Strateji, Aylık. Alanlar sürükle-bırak ile değiştirilebilir, tablo Excel'e aktarılabilir. Sağ panelde davranış istatistikleri (işlemde kalma süresi, ortalama risk, planlanan RR, seriler) ve en güçlü / en zayıf sembol-seans-yön kombinasyonları. Seanslar New York saatine göre, yaz/kış saati farkı dahil dakika hassasiyetinde hesaplanır.
- **Yapay zeka koçu:** Gemini ile koç raporu ve işlemler hakkında soru-cevap (ayrıntılar aşağıda).
- **Chart Vault:** Chart Vault web uygulamasındaki Journal işlemlerini içe aktarma (ayrıntılar aşağıda).
- **Tanımlar:** Hesaplar (risk kuralları dahil), enstrümanlar, stratejiler, etiketler. Hepsi tek bir generic `EntityListForm<T>` sınıfından türer.
- **Aylık rapor (PDF):** Üst çubuktaki **Aylık rapor** düğmesi. DevExpress XtraReports ile kodla kurulan, yazdırılabilir rapor: KPI özeti ve önceki ayla karşılaştırma, equity curve, günlük kâr/zarar grafiği, otomatik gözlemler, setup / sembol / seans / gün kırılımları ve ayın tüm işlemleri. İsteğe bağlı olarak Gemini'nin yazdığı kısa bir koç yorumu (ayın verileri, kural uyumu ve günlük notlara göre) ve kural uyumu tablosu eklenir. Önizlenebilir veya PDF olarak kaydedilebilir. Hesaplar `MonthlyReportService`'te (Services katmanı), rapor tasarımı `MonthlyReport`'ta (UI katmanı).
- **Yedekleme:** Tanımlar sayfasında **Yedek al** tüm veriyi (veritabanı, ekran görüntüleri, koç raporları) kullanıcının seçtiği yere tek bir `.zip` olarak kaydeder; veritabanı SQLite'ın yedekleme komutuyla tutarlı şekilde kopyalanır. **Yedekten yükle** önce mevcut veriyi otomatik yedekler (`%LocalAppData%\EdgeBook\backups`), sonra yedeği geri yükleyip uygulamayı yeniden başlatır.
- **Bu hatayı yapmasaydım?:** Analiz sayfasındaki kart, bir hataya giren işlemler hiç açılmasaydı net sonucun ne olacağını gösterir: FOMO / intikam işlemleri, kural çiğnenen işlemler, en zayıf gün ve en zayıf seans. Her hata `ITradingMistake` arayüzünü uygulayan ayrı bir sınıftır; `WhatIfService` hepsini aynı şekilde çalıştırır. Hesap yalnızca geçmişe bakar, gelecekteki kazancı garanti etmez.
- **Strateji kontrol listesi:** Her stratejiye kurallar (`StrategyRule`) tanımlanır; işlem girerken uyulan kurallar işaretlenir (`TradeRuleCheck`, işlem ↔ kural çoka-çok ara tablosu, bileşik anahtar). Analiz sayfasında "Kural uyumu" kartı ve hazır analizi: kurala uyulan / çiğnenen işlemlerin karşılaştırması ve en çok çiğnenen kurallar (`RuleComplianceService`).
- **Günlük notlar:** Takvimde seçilen günün seans öncesi planı, gün sonu değerlendirmesi ve duygu durumu (`DailyNote`). Notlu günler takvimde işaretlenir.
- **Yenilikler:** Güncellemeden sonraki ilk açılışta o sürümde gelen özellikler gösterilir (`ReleaseNotes.cs`). Sürüm yazısına tıklayınca da açılır.

## Yeni sürüm yayınlama (geliştirici)

Kurulum dosyası ve güncelleme paketleri [Velopack](https://velopack.io) ile üretilir ve GitHub Releases'a yüklenir. Yayınlar geliştiricinin bilgisayarından [release.ps1](release.ps1) betiğiyle yapılır:

1. `TradingJournal.UI/Helpers/ReleaseNotes.cs` dosyasına yeni sürümün maddelerini ekleyin; kullanıcılar güncellemeden sonra bunları "Yenilikler" penceresinde görür.
2. Repo klasöründe, PowerShell'de:

```powershell
$env:GITHUB_TOKEN = "github_pat_..."   # dosyaya yazmayın
.\release.ps1 -Version 1.0.6
```

Betik uygulamayı self-contained derler, `vpk pack` ile kurulum ve güncelleme paketlerini üretir ve `vpk upload github` ile yayınlar. Gemini anahtarı doluysa durur; anahtar pakete hiçbir zaman konmaz. Paket kimliği `EdgeBookApp`tir; uygulama `%LocalAppData%\EdgeBookApp` altına kurulur, veriler ayrı klasörde (`%LocalAppData%\EdgeBook`) kalır.

Aynı işi GitHub'ın sunucusunda yapan bir iş akışı da hazırdır ([release.yml](.github/workflows/release.yml)); çalışması için DevExpress NuGet anahtarının repoya secret olarak eklenmesi gerekir. Şu ana kadarki sürümler bu yolla yayınlanmamıştır.

## Örnek veri

**Tanımlar → Örnek veri oluştur** ayrı bir "Demo Prop Hesap (örnek veri)" hesabına son 4 aya yayılmış ~180 işlem ekler (`TradingJournal.Services/Demo/DemoDataGenerator`). Veriye bilinçli örüntüler gizlenmiştir (Londra Long işlemleri güçlü, NY öğleden sonra Short ve Cuma zayıf, FOMO/Revenge zararlı, kazananlar erken kapatılıyor); analiz ekranları ve yapay zeka koçu bunları bulabilmelidir. Genel tablo dengelidir: hesap makul bir kârla biter, ama düzeltilecek belirgin hatalar içerir. **Örnek verileri sil** hepsini kaldırır, kullanıcının kendi verisine dokunmaz.

## Chart Vault entegrasyonu

**Chart Vault** sayfası, Chart Vault web uygulamasının Journal kayıtlarını Supabase REST API'si üzerinden okur ve EdgeBook'a aktarır (`TradingJournal.Services/Import`).

- `IJournalImporter` arayüzü → `ChartVaultApiImporter` (e-posta/şifre ile `/auth/v1/token`, ardından `/rest/v1/journal_entries`). Sadece okuma yapılır.
- Sadece girilmiş işlemler aktarılır (`open`, `tp`, `sl`, `be`, `manual`); bekleyen ve gerçekleşmeyen planlar atlanır.
- Chart Vault işlemleri R cinsindendir. Lot/miktar, seçilen hesabın bakiyesi ve "işlem başı risk %" değerinden hesaplanır.
- Her işlem `ExternalId` (`chartvault:<uuid>`) ile işaretlenir; tekrar aktarımda aynı işlem eklenmez.
- **Grafik görselleri:** Chart Vault'ta Journal'a eklerken kaydedilen grafik görseli, `GET {SiteUrl}/api/journal/shots?ids=…` uç noktasından kısa süreli imzalı adreslerle indirilir ve işleme ekran görüntüsü olarak eklenir. WebP görseller SkiaSharp ile PNG'ye çevrilir. Aynı görsel tekrar indirilmez. Site adresi varsayılan olarak `https://chart-vault-mu.vercel.app`; gerekirse `appsettings.Local.json`'da `ChartVault:SiteUrl` ile değiştirilebilir.
- Kullanıcı sadece Chart Vault e-posta ve şifresini girer; şifre kaydedilmez.
- Chart Vault'un Supabase adresi ve publishable key'i geliştirici ayarıdır: `TradingJournal.UI/appsettings.Local.example.json` dosyasını `appsettings.Local.json` adıyla kopyalayıp doldurun. Bu dosya `.gitignore`'dadır ve derlemede exe'nin yanına kopyalanır.

## Yapay zeka koçu

**Yapay zeka koçu** sayfası Google Gemini API'sini HttpClient ile çağırır (`TradingJournal.Services/Ai`).

- **Koç raporu:** Güçlü yanlar, zayıf noktalar (seans / sembol / yön / killzone / gün / etiket kırılımları), davranış (işlemde kalma süresi, risk) ve önümüzdeki hafta için 3 kural. Rapor hesap başına kaydedilir; tekrar açınca kota harcanmaz.
- **Koça sor:** İşlemler hakkında serbest soru-cevap (önceki mesajlar bağlam olarak gönderilir), hazır soru önerileri.
- Modele ham veritabanı değil, `TradingContextBuilder` ile hazırlanmış istatistik özeti ve son 40 işlemin kısa açıklaması gönderilir. Hesaplama uygulamada yapılır, model sadece yorumlar.
- `IAiProvider` arayüzü → `GeminiProvider`. Başka bir model (Claude, yerel Ollama) aynı arayüzle eklenebilir.
- Her kullanıcı kendi ücretsiz Gemini anahtarını girer (aistudio.google.com/apikey). Anahtar Windows DPAPI ile şifrelenip `%LocalAppData%\EdgeBook\gemini.key` dosyasında saklanır. İsteğe bağlı yedek anahtar `appsettings.Local.json` içindeki `Ai:GeminiApiKey` alanına yazılabilir.
- Kota dolduğunda (HTTP 429) veya anahtar geçersiz olduğunda uygulama anlaşılır bir mesaj gösterir.
- Model adı sabit değildir: ayarlanan model bulunamazsa hesabın erişebildiği en güncel Flash modeli otomatik seçilir. Model yoğunsa (503) ya da zamanında cevap vermezse, hafif Flash-Lite modelleri dahil en fazla 4 model sırayla denenir.

## Yapay zeka kullanımı hakkında

Bu projenin geliştirilmesinde kod yardımı için yapay zeka asistanı (Anthropic Claude) kullanılmıştır; ilgili commit'lerde `Co-Authored-By` satırıyla belirtilmiştir. Ders yönergesi gereği yapay zeka kullanımı yazılı raporda da açıklanmıştır.
