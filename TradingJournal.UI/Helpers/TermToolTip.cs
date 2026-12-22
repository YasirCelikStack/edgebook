using DevExpress.Utils;

namespace TradingJournal.UI.Helpers;

// Bir kontrolün üstüne gelince terimin açıklamasını DevExpress SuperToolTip ile gösterir.
public static class TermToolTip
{
    private static readonly ToolTipController Controller = new()
    {
        ToolTipType = ToolTipType.SuperTip,
        InitialDelay = 250,
        AutoPopDelay = 20000   // Varsayılan 5 saniye, okumaya yetmiyor.
    };

    public static void Attach(Control control, TradingTerm term)
    {
        var tip = new SuperToolTip();
        tip.Items.Add(new ToolTipTitleItem { Text = term.Name });
        tip.Items.Add(new ToolTipItem { Text = term.Description });
        tip.Items.Add(new ToolTipSeparatorItem());
        tip.Items.Add(new ToolTipItem { Text = $"Örnek: {term.Example}" });
        Controller.SetSuperTip(control, tip);
    }
}
