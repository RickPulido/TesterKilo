using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModuloMig.Vista.Interfaz
{
    public interface IAdminView
    {
        // === EVENTOS ===
        event EventHandler SaveRequested;
        event EventHandler<int?> PlantFilterChanged;
        event EventHandler<string> UserSearchChanged;
        event EventHandler<ModuleSelectionEventArgs> ModuleSelected;

        // === MÉTODOS ===
        void LoadUsers(DataTable users);
        void LoadModules(DataTable modules);
        void LoadOverrides(DataTable overrides);
        void EnableSaveButton(bool enabled);
        void HighlightUnsavedChanges();
        void UpdateStatus(string message);
        void ShowMessage(string message, string title, MessageType type);
    }

    public class ModuleSelectionEventArgs : EventArgs
    {
        public string ButtonName { get; set; }
    }

    public enum MessageType
    {
        Info,
        Warning,
        Error,
        Question
    }
}