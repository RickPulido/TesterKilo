using System.Collections.Generic;
using System.Windows.Forms;
using ModuloMig.Modelo;

namespace ModuloMig.Servicio
{
    /// <summary>
    /// Interface para gestión de roles y permisos de visibilidad.
    /// </summary>
    public interface IRoleManager
    {
        /// <summary>
        /// Obtiene el nombre descriptivo del rol.
        /// </summary>
        string GetRoleName(int typeAut);

        /// <summary>
        /// Aplica visibilidad de tabs según rol del usuario.
        /// </summary>
        void ApplyVisibility(
            TabControl tabMain,
            TabPage tabAdmin,
            TabPage tabConfig,
            int typeAut,
            string empId,
            OverridesStore store,
            IEnumerable<ModuleDef> modules);

        /// <summary>
        /// Determina si un usuario puede ver un módulo específico.
        /// </summary>
        bool CanSeeModule(
            string buttonName,
            ModuleDef module,
            int userRole,
            string empId,
            OverridesStore store);

        /// <summary>
        /// Genera diagnóstico de acceso a un módulo.
        /// </summary>
        string DiagnoseModuleAccess(
            string buttonName,
            ModuleDef module,
            int userRole,
            string empId,
            OverridesStore store);

        /// <summary>
        /// Verifica si el usuario tiene acceso a algún módulo TEST.
        /// </summary>
        bool HasAccessToAnyTestModule(
            int userRole,
            string empId,
            OverridesStore store,
            IEnumerable<ModuleDef> modules);
    }
}
