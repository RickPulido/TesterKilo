using System.Windows.Forms;

namespace ModuloMig.Vista.Interfaz
{
    /// <summary>
    /// Interface para helpers de UI.
    /// </summary>
    public interface IUIHelpers
    {
        /// <summary>
        /// Posiciona las cajas de búsqueda en los headers.
        /// </summary>
        void PositionHeaderSearchBoxes(
            Panel pnlOpHeader, Button btnOpRefrescar, TextBox txtOpSearch,
            Panel pnlConsHeader, TextBox txtConsSearch);

        /// <summary>
        /// Activa doble buffer para suavizar el scroll/dibujo de DataGridView.
        /// </summary>
        void EnableDgvDoubleBuffer(DataGridView dgv);
    }
}
