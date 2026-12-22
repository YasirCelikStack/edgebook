using DevExpress.Utils;
using DevExpress.XtraGrid.Views.Grid;
using TradingJournal.UI.Theming;

namespace TradingJournal.UI.Helpers;

// Listelerin ortak seçim görünümü: tek hücre değil, satırın tamamı seçilmiş görünür.
public static class GridStyler
{
    private static readonly Color SelectedRow = Theme.Tint(Theme.Accent, 0.28);

    public static void UseRowSelection(GridView view)
    {
        // Tıklanan hücrenin çevresindeki çerçeveyi ve hücreye özel rengi kaldır.
        view.FocusRectStyle = DrawFocusRectStyle.None;
        view.OptionsSelection.EnableAppearanceFocusedCell = false;

        // Seçili satır mavi tonda; odak detay paneline geçince de aynı renkte kalır.
        view.Appearance.FocusedRow.BackColor = SelectedRow;
        view.Appearance.SelectedRow.BackColor = SelectedRow;
        view.Appearance.HideSelectionRow.BackColor = SelectedRow;

        // Farenin üstünde durduğu satır hafifçe aydınlanır: satırın tıklanabilir olduğu anlaşılır.
        view.OptionsSelection.EnableAppearanceHotTrackedRow = DefaultBoolean.True;
        view.Appearance.HotTrackedRow.BackColor = Theme.CardHover;
    }
}
