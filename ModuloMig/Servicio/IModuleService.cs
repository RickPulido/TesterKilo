using System;
using System.Data;
using System.Windows.Forms;
using ModuloMig.Modelo;

namespace ModuloMig.Servicio
{
    /// <summary>
    /// Interface para servicio de gestión de módulos.
    /// </summary>
    public interface IModuleService
    {
        /// <summary>
        /// Carga los módulos desde la base de datos.
        /// </summary>
        DataTable LoadModules(int? plant);

        /// <summary>
        /// Pinta los botones de módulos en los paneles especificados.
        /// </summary>
        void PaintButtons(
            DataTable dtModules,
            FlowLayoutPanel panel,
            FlowLayoutPanel secondPanel,
            ContextMenuStrip context,
            ToolTip tips,
            Func<string, ModuleDef, bool> canSee);

        /// <summary>
        /// Actualiza la visibilidad de los botones según permisos.
        /// </summary>
        void RefreshVisibility(
            FlowLayoutPanel panel,
            FlowLayoutPanel secondPanel,
            Func<string, ModuleDef, bool> canSee);

        /// <summary>
        /// Lanza un módulo ejecutable.
        /// </summary>
        void LaunchModule(
            string buttonName,
            ModuleDef module,
            bool asAdmin,
            string[] allowedRoots,
            Action<string> setStatus);

        /// <summary>
        /// Conecta los eventos click a los botones de módulos.
        /// </summary>
        void WireButtons(
            FlowLayoutPanel panel,
            FlowLayoutPanel secondPanel,
            EventHandler clickHandler);
    }
}
