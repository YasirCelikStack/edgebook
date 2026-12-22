using System.ComponentModel;
using System.Runtime.InteropServices;
using TradingJournal.UI.Theming;

namespace TradingJournal.UI.Controls;

// Kaydırma çubuğu da koyu olan, salt okunur metin alanı.
// RichTextBox'ın çubuğunu Windows çizer; koyu görünmesi için Windows'un kendi koyu teması istenir.
[DesignerCategory("Code")]
public class DarkRichTextBox : RichTextBox
{
    public DarkRichTextBox()
    {
        ReadOnly = true;
        BorderStyle = BorderStyle.None;
        BackColor = Theme.Card;
        ForeColor = Theme.Text;
        DetectUrls = false;
        ScrollBars = RichTextBoxScrollBars.Vertical;
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        try
        {
            SetPreferredAppMode(1);               // 1 = koyu temaya izin ver
            AllowDarkModeForWindow(Handle, true);
            SetWindowTheme(Handle, "DarkMode_Explorer", null);
        }
        catch (Exception ex) when (ex is EntryPointNotFoundException or DllNotFoundException)
        {
            // Eski Windows sürümünde koyu çubuk yok; standart çubukla devam et.
        }
    }

    [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
    private static extern int SetWindowTheme(IntPtr hWnd, string? subAppName, string? subIdList);

    // Bu iki işlevin adı yok, yalnızca sıra numarası var (Windows 10 1903 ve sonrası).
    [DllImport("uxtheme.dll", EntryPoint = "#135")]
    private static extern int SetPreferredAppMode(int mode);

    [DllImport("uxtheme.dll", EntryPoint = "#133")]
    [return: MarshalAs(UnmanagedType.U1)]
    private static extern bool AllowDarkModeForWindow(IntPtr hWnd, [MarshalAs(UnmanagedType.U1)] bool allow);
}
