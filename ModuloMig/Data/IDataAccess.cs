using System.Data;
using ModuloMig.Modelo;

namespace ModuloMig.Data
{
    /// <summary>
    /// Interface para acceso a datos del sistema de módulos.
    /// </summary>
    public interface IDataAccess
    {
        /// <summary>
        /// Obtiene todos los módulos, opcionalmente filtrados por planta.
        /// </summary>
        DataTable GetModules(int? plant);

        /// <summary>
        /// Inserta o actualiza un módulo.
        /// </summary>
        void UpsertModule(DataRow row);

        /// <summary>
        /// Elimina un módulo por su ButtonName.
        /// </summary>
        void DeleteModule(string buttonName);

        /// <summary>
        /// Obtiene todos los usuarios del sistema.
        /// </summary>
        DataTable GetUsers();

        /// <summary>
        /// Actualiza los usuarios modificados.
        /// </summary>
        void UpdateUsers(DataTable users);

        /// <summary>
        /// Obtiene todos los overrides de permisos.
        /// </summary>
        OverridesStore GetOverrides();

        /// <summary>
        /// Reemplaza los overrides de un módulo específico.
        /// </summary>
        void ReplaceOverrides(string buttonName, DataTable overridesView);

        void SaveAdminChanges(DataTable dtUsers, DataTable dtOverridesView, string currentModuleButtonName);


    }
}
