using System.ComponentModel;
using DevExpress.XtraEditors;
using TradingJournal.Core.Entities;
using TradingJournal.Services.Ai;
using TradingJournal.Services.Configuration;
using TradingJournal.UI.Controls;
using TradingJournal.UI.Forms;
using TradingJournal.UI.Helpers;
using TradingJournal.UI.Theming;

namespace TradingJournal.UI.Pages;

// Yapay zeka koçu: solda haftalık koç raporu, sağda işlemlerin hakkında soru-cevap.
// Gönderilen veri: hazır hesaplanmış istatistikler + son 40 işlemin özeti (TradingContextBuilder).
[DesignerCategory("Code")]
public class CoachPage : PageBase
{
    private static readonly string[] SuggestedQuestions =
    [
        "Hangi seansta ve yönde en çok kaybediyorum?",
        "Kazananlarımı erken mi kapatıyorum?",
        "En güvenebileceğim kurulum hangisi?",
        "Risk yönetimim nasıl, nereyi düzeltmeliyim?",
        "Etiketlerime göre duygusal hatalarım neler?"
    ];

    private readonly Label _keyStatus = new() { AutoSize = true, Font = Theme.Body, ForeColor = Theme.TextMuted, Margin = new Padding(4, 10, 12, 0) };
    private readonly FlatButton _keyButton = new("Anahtar ayarla", "\uE8D7");
    private readonly FlatButton _testButton = new("Bağlantıyı test et", "\uE9D9");

    private readonly CardPanel _reportCard = new("Koç raporu");
    private readonly RichTextBox _reportText = CreateTextBox();
    private readonly FlatButton _reportButton = new("Rapor oluştur", "\uE945", primary: true);

    private readonly CardPanel _chatCard = new("Koça sor") { Hint = "her soru 1 istek" };
    private readonly RichTextBox _chatText = CreateTextBox();
    private readonly TextEdit _question = new();
    private readonly FlatButton _askButton = new("Sor", "\uE724", primary: true);

    private readonly List<ChatMessage> _history = new();
    private List<Trade> _trades = new();
    private bool _busy;

    public CoachPage(AppState state) : base(state)
    {
        _keyButton.Click += async (_, _) => await EditKeyAsync();
        _testButton.Click += async (_, _) => await TestConnectionAsync();
        _reportButton.Click += async (_, _) => await CreateReportAsync();
        _askButton.Click += async (_, _) => await AskAsync(_question.Text);
        _question.Properties.NullValuePrompt = "İşlemlerin hakkında bir soru yaz ve Enter'a bas...";
        _question.KeyDown += async (_, e) =>
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            await AskAsync(_question.Text);
        };

        var top = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 50, BackColor = Theme.Background, WrapContents = false };
        top.Controls.Add(_keyStatus);
        top.Controls.Add(_keyButton);
        top.Controls.Add(_testButton);

        // Sol: rapor
        var reportBottom = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 46, BackColor = Theme.Card, FlowDirection = FlowDirection.RightToLeft };
        reportBottom.Controls.Add(_reportButton);
        _reportCard.Controls.Add(_reportText);
        _reportCard.Controls.Add(reportBottom);

        // Sağ: sohbet
        var suggestions = new FlowLayoutPanel { BackColor = Theme.Card, Padding = new Padding(0, 4, 0, 4) };
        foreach (string q in SuggestedQuestions)
        {
            var chip = new FlatButton(q) { Height = 30, Font = Theme.Small };
            chip.Click += async (_, _) => await AskAsync(q);
            suggestions.Controls.Add(chip);
        }

        var inputRow = new TableLayoutPanel { ColumnCount = 2, BackColor = Theme.Card };
        inputRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        inputRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90));
        _question.Dock = DockStyle.Fill;
        _question.Margin = new Padding(0, 6, 8, 0);
        inputRow.Controls.Add(_question, 0, 0);
        inputRow.Controls.Add(_askButton, 1, 0);

        // Sohbet, öneri düğmeleri ve soru satırı alttan üste doğru elle yerleştirilir.
        // Eskiden öneri paneli Dock=Bottom iken yerleşim sırasında kendi yüksekliğini değiştiriyordu; panel aşağı doğru
        // uzayıp soru kutusunun ve "Sor" düğmesinin üstünü örtüyordu. Burada soru satırının yeri her zaman ayrılır.
        var chatBody = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Card };
        _chatText.Dock = DockStyle.None;
        chatBody.Controls.Add(_chatText);
        chatBody.Controls.Add(suggestions);
        chatBody.Controls.Add(inputRow);
        chatBody.Layout += (_, _) =>
        {
            const int inputHeight = 44;
            int width = chatBody.ClientSize.Width;
            int height = chatBody.ClientSize.Height;
            if (width <= 0 || height <= inputHeight) return;   // sayfa henüz görünmüyor ya da pencere simge durumunda

            int inputTop = height - inputHeight;
            // Düğmeler genişliğe göre kaç satıra sığıyorsa o kadar yer ister; en fazla soru satırının üstündeki alanı alır.
            int wanted = suggestions.GetPreferredSize(new Size(width, 0)).Height;
            int suggestionsTop = Math.Max(0, inputTop - wanted);

            inputRow.SetBounds(0, inputTop, width, inputHeight);
            suggestions.SetBounds(0, suggestionsTop, width, inputTop - suggestionsTop);
            _chatText.SetBounds(0, 0, width, suggestionsTop);
        };
        _chatCard.Controls.Add(chatBody);

        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = Theme.Background };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));
        _reportCard.Dock = DockStyle.Fill;
        _chatCard.Dock = DockStyle.Fill;
        root.Controls.Add(_reportCard, 0, 0);
        root.Controls.Add(_chatCard, 1, 0);

        Controls.Add(root);
        Controls.Add(top);

        AppendChat(false, "Merhaba! İşlemlerin hakkında ne merak ediyorsan sor. Aşağıdaki hazır sorulardan birine de tıklayabilirsin.");
    }

    public override string Title => "Yapay zeka koçu";
    public override string Subtitle => "Gemini, istatistiklerini yorumlar: güçlü/zayıf yönler, davranış hataları ve haftalık kurallar";

    // Rapor ve sohbet hangi hesaba ait: hesap değişince ayrı rapor saklanır.
    private string ScopeKey => State.AccountId is int id ? $"account:{id}" : "all";

    public override async Task RefreshAsync()
    {
        _trades = await State.LoadTradesAsync();
        UpdateKeyStatus();
        ShowSavedReport();
    }

    private void UpdateKeyStatus()
    {
        bool hasKey = AiKeyStore.ResolveKey() is not null;
        _keyStatus.Text = (hasKey ? "✓ " : "⚠ ") + AiKeyStore.Describe();
        _keyStatus.ForeColor = hasKey ? Theme.Profit : Theme.Warning;
    }

    private void ShowSavedReport()
    {
        // Anahtar yoksa önce nasıl alınacağını anlat; rapor düğmesi anahtar penceresini açsın.
        if (AiKeyStore.ResolveKey() is null)
        {
            _reportCard.Hint = null;
            SetReportText("BAŞLAMADAN ÖNCE\n" + Forms.AiKeyForm.HowToText, Theme.Text);
            _reportButton.Text = "Anahtar ekle";
            _reportCard.Invalidate();
            return;
        }

        CoachReport? report = CoachReportStore.Load(ScopeKey);
        if (report is null)
        {
            _reportCard.Hint = null;
            SetReportText("Henüz rapor yok.\n\n\"Rapor oluştur\" düğmesine bas; koç işlemlerini inceleyip güçlü ve zayıf yönlerini, " +
                          "davranış hatalarını ve önümüzdeki hafta için 3 kuralı yazsın.\n\nRapor kaydedilir; tekrar açınca kota harcanmaz.",
                Theme.TextMuted);
            _reportButton.Text = "Rapor oluştur";
        }
        else
        {
            _reportCard.Hint = $"{report.CreatedAt:dd.MM.yyyy HH:mm} · {report.Provider}";
            SetReportText(report.Text, Theme.Text);
            _reportButton.Text = "Yeni rapor oluştur";
        }
        _reportCard.Invalidate();
    }

    // ---------------- Komutlar ----------------

    private TradingCoachService CreateCoach()
        => new(new GeminiProvider(AiKeyStore.ResolveKey(), AppSettings.Current.Ai.GeminiModel));

    private string ScopeName => State.AccountId is null
        ? "tüm hesaplar"
        : _trades.FirstOrDefault()?.Account?.Name is string name ? $"\"{name}\" hesabı" : "seçili hesap";

    private async Task CreateReportAsync()
    {
        if (_busy) return;
        if (AiKeyStore.ResolveKey() is null)
        {
            await EditKeyAsync();
            return;
        }
        await RunBusyAsync(async () =>
        {
            SetReportText("Koç işlemlerini inceliyor... (genelde 15-45 saniye; Gemini yoğunsa 3 dakikayı bulabilir)", Theme.TextMuted);
            await CreateCoach().CreateReportAsync(_trades, ScopeKey, ScopeName);
            ShowSavedReport();
        }, onAiError: ShowReportError);
    }

    // Yeni rapor alınamazsa kayıtlı rapor kaybolmasın: hata kısaca üstte, eski rapor altında gösterilir.
    private void ShowReportError(AiException ex)
    {
        CoachReport? saved = CoachReportStore.Load(ScopeKey);
        if (saved is null)
        {
            SetReportText(ex.Message, ErrorColor(ex));
            return;
        }

        ShowSavedReport();
        string note = $"{ex.Message.Split('\n')[0]}\nAşağıda kayıtlı son rapor var ({saved.CreatedAt:dd.MM.yyyy HH:mm}).\n\n";
        SetReportText(saved.Text, Theme.Text, note, ErrorColor(ex));
    }

    private async Task AskAsync(string question)
    {
        if (_busy || string.IsNullOrWhiteSpace(question)) return;
        question = question.Trim();
        _question.Text = string.Empty;
        AppendChat(true, question);

        await RunBusyAsync(async () =>
        {
            AppendChat(false, "Düşünüyor... (genelde 10-30 saniye sürer)", Theme.TextFaint);
            string answer = await CreateCoach().AskAsync(_trades, ScopeName, _history, question);
            RemoveLastChatLine();
            AppendChat(false, answer);

            _history.Add(new ChatMessage(true, question));
            _history.Add(new ChatMessage(false, answer));
        }, onAiError: ex =>
        {
            RemoveLastChatLine();
            AppendChat(false, ex.Message, ErrorColor(ex));
        });
    }

    private static Color ErrorColor(AiException ex) => ex is AiQuotaExceededException ? Theme.Warning : Theme.Loss;

    // Kota / anahtar / bağlantı hataları beklenen durumlar: hata kutusu yerine ilgili alanda sakin bir mesaj gösterilir.
    // Bağlantıyı adım adım dener ve sonucu sohbet alanına yazar. Model listesi kota harcamaz;
    // kısa deneme cevabı 1 istek harcar.
    private async Task TestConnectionAsync()
    {
        if (_busy) return;
        _busy = true;
        _testButton.Enabled = _reportButton.Enabled = _askButton.Enabled = false;
        AppendChat(false, "Bağlantı test ediliyor... (en fazla 1-2 dakika)", Theme.TextFaint);
        try
        {
            var provider = new GeminiProvider(AiKeyStore.ResolveKey(), AppSettings.Current.Ai.GeminiModel);
            string result = await provider.DiagnoseAsync();
            RemoveLastChatLine();
            AppendChat(false, result, result.Contains('✗') ? Theme.Warning : Theme.Profit);
        }
        catch (AiException ex)
        {
            RemoveLastChatLine();
            AppendChat(false, ex.Message, ErrorColor(ex));
        }
        finally
        {
            _busy = false;
            _testButton.Enabled = _reportButton.Enabled = _askButton.Enabled = true;
        }
    }

    private async Task RunBusyAsync(Func<Task> action, Action<AiException> onAiError)
    {
        _busy = true;
        _reportButton.Enabled = _askButton.Enabled = false;
        try
        {
            await action();
        }
        catch (AiException ex)
        {
            onAiError(ex);
            if (ex is AiAuthenticationException)
                UpdateKeyStatus();
        }
        catch (Exception ex)
        {
            onAiError(new AiException("Beklenmeyen bir hata oluştu."));
            ErrorHelper.Show(FindForm(), ex);
        }
        finally
        {
            _busy = false;
            _reportButton.Enabled = _askButton.Enabled = true;
        }
    }

    private async Task EditKeyAsync()
    {
        using var form = new AiKeyForm();
        if (form.ShowDialog(FindForm()) == DialogResult.OK)
        {
            UpdateKeyStatus();
            ShowSavedReport();
            if (AiKeyStore.ResolveKey() is not null)
                AppendChat(false, "Anahtar kaydedildi. \"Rapor oluştur\"a basabilir ya da bir soru sorabilirsin.");
        }
        await Task.CompletedTask;
    }

    // ---------------- Metin alanları ----------------

    private static RichTextBox CreateTextBox() => new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        BorderStyle = BorderStyle.None,
        BackColor = Theme.Card,
        ForeColor = Theme.Text,
        Font = new Font(Theme.FontName, 10.5f),
        DetectUrls = false,
        ScrollBars = RichTextBoxScrollBars.Vertical
    };

    // note: raporun üstünde ayrı renkte gösterilecek kısa bilgi (isteğe bağlı).
    private void SetReportText(string text, Color color, string? note = null, Color noteColor = default)
    {
        _reportText.Clear();
        if (note is not null)
        {
            _reportText.SelectionFont = _reportText.Font;
            _reportText.SelectionColor = noteColor;
            _reportText.AppendText(note);
        }
        _reportText.SelectionColor = color;
        foreach (string line in text.Split('\n'))
        {
            string trimmed = line.TrimEnd('\r');
            // BÜYÜK HARFLE yazılmış satırları başlık olarak vurgula.
            bool isHeading = trimmed.Length > 3 && trimmed == trimmed.ToUpper(new System.Globalization.CultureInfo("tr-TR"))
                             && trimmed.Any(char.IsLetter);
            _reportText.SelectionFont = isHeading ? new Font(Theme.FontName, 11f, FontStyle.Bold) : _reportText.Font;
            _reportText.SelectionColor = isHeading ? Theme.Accent : color;
            _reportText.AppendText((isHeading ? "\n" : "") + trimmed + "\n");
        }
        _reportText.SelectionStart = 0;
        _reportText.ScrollToCaret();
    }

    private int _lastLineStart = -1;

    private void AppendChat(bool fromUser, string text, Color? color = null)
    {
        _lastLineStart = _chatText.TextLength;
        _chatText.SelectionStart = _chatText.TextLength;
        _chatText.SelectionFont = new Font(Theme.FontName, 9f, FontStyle.Bold);
        _chatText.SelectionColor = fromUser ? Theme.Accent : Theme.Profit;
        _chatText.AppendText(fromUser ? "Sen\n" : "Koç\n");
        _chatText.SelectionFont = _chatText.Font;
        _chatText.SelectionColor = color ?? Theme.Text;
        _chatText.AppendText(text.Trim() + "\n\n");
        _chatText.SelectionStart = _chatText.TextLength;
        _chatText.ScrollToCaret();
    }

    // "Düşünüyor..." satırını cevap gelince ya da hata olunca kaldırır.
    private void RemoveLastChatLine()
    {
        if (_lastLineStart < 0 || _lastLineStart > _chatText.TextLength) return;
        _chatText.ReadOnly = false;
        _chatText.Select(_lastLineStart, _chatText.TextLength - _lastLineStart);
        _chatText.SelectedText = string.Empty;
        _chatText.ReadOnly = true;
        _lastLineStart = -1;
    }
}
