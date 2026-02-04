using System;
using System.Data;

namespace ModuloMig.Vista.Interfaz
{
    /// <summary>
    /// Interface para la vista de configuración de módulos.
    /// </summary>
    public interface IConfigView
    {
        // Eventos
        event EventHandler NewModuleRequested;
        event EventHandler<ConfigModuleEventArgs> EditModuleRequested;
        event EventHandler<ConfigModuleEventArgs> DeleteModuleRequested;

        // Métodos
        void LoadModules(DataTable dtModules);
        void UpdateStatus(string message);
        void ShowMessage(string message, string title, ConfigMessageType type);
    }

    /// <summary>
    /// Tipos de mensajes para mostrar al usuario.
    /// </summary>
    public enum ConfigMessageType
    {
        Info,
        Warning,
        Error,
        Question
    }

    /// <summary>
    /// Argumentos para eventos de módulos en configuración.
    /// </summary>
    public class ConfigModuleEventArgs : EventArgs
    {
        public string ButtonName { get; set; }
        public Modelo.ModuleDef Module { get; set; }
        public bool AsAdmin { get; set; }
    }
}
