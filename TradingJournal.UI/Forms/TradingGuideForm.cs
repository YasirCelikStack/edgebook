using System.ComponentModel;
using DevExpress.XtraEditors;
using TradingJournal.UI.Controls;
using TradingJournal.UI.Helpers;
using TradingJournal.UI.Theming;

namespace TradingJournal.UI.Forms;

// "Trading nedir?" penceresi: trading bilmeyen birine kavramları ve paneldeki göstergeleri örneklerle anlatır.
[DesignerCategory("Code")]
public class TradingGuideForm : XtraForm
{
    private const int TextWidth = 600;

    public TradingGuideForm()
    {
        Text = "Trading nedir?";
        StartPosition = FormStartPosition.CenterParent;
        AppIcon.Apply(this);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        BackColor = Theme.Background;
        ClientSize = new Size(680, 640);

        var list = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = Theme.Background,
            Padding = new Padding(24, 20, 24, 8)
        };

        AddLabel(list, "Trading nedir?", Theme.Title, Theme.Text, bottom: 4);
        AddLabel(list, "EdgeBook, trader'ın işlemlerini kaydedip nerede hata yaptığını görmesini sağlar. " +
                       "Ekranlardaki kavramlar kısaca şöyle:", Theme.Body, Theme.TextMuted, bottom: 18);

        AddSection(list, "TEMEL KAVRAMLAR", TradingTerms.Basics);
        AddSection(list, "PANELDEKİ GÖSTERGELER", TradingTerms.Indicators);

        AddLabel(list, "Trading'de para kaybedilebilir. EdgeBook bir kayıt ve analiz aracıdır, yatırım tavsiyesi vermez.",
            Theme.Small, Theme.TextFaint, bottom: 8);

        var scroller = new XtraScrollableControl { Dock = DockStyle.Fill, BackColor = Theme.Background };
        scroller.Appearance.BackColor = Theme.Background;
        scroller.Controls.Add(list);

        var ok = new FlatButton("Anladım", Theme.Glyph.Check, primary: true);
        ok.Click += (_, _) => Close();
        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom, Height = 60, FlowDirection = FlowDirection.RightToLeft,
            BackColor = Theme.Background, Padding = new Padding(16, 10, 16, 10)
        };
        buttons.Controls.Add(ok);

        Controls.Add(scroller);
        Controls.Add(buttons);
        KeyPreview = true;
        KeyDown += (_, e) => { if (e.KeyCode is Keys.Escape or Keys.Enter) Close(); };
    }

    private static void AddSection(FlowLayoutPanel list, string title, IEnumerable<TradingTerm> terms)
    {
        AddLabel(list, title, Theme.SmallBold, Theme.Accent, bottom: 8);
        foreach (TradingTerm term in terms)
        {
            AddLabel(list, term.Name, Theme.Heading, Theme.Text, bottom: 2);
            AddLabel(list, term.Description, Theme.Body, Theme.TextMuted, bottom: 2);
            AddLabel(list, $"Örnek: {term.Example}", Theme.Body, Theme.Profit, bottom: 14);
        }
    }

    private static void AddLabel(FlowLayoutPanel list, string text, Font font, Color color, int bottom)
        => list.Controls.Add(new Label
        {
            Text = text,
            AutoSize = true,
            MaximumSize = new Size(TextWidth, 0),
            Font = font,
            ForeColor = color,
            Margin = new Padding(0, 0, 0, bottom)
        });
}
