using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text;
using System.Threading.Tasks;
using static ModuloMig.Data.ModuloRepository;

namespace ModuloMig.Vista.Interfaz
{
    public interface IMainView
    {
        // === PROPIEDADES DE ESTADO ===
        int CurrentTabIndex { get; set; }
        bool IsAdminMode { get; }

        // === EVENTOS ===
        event EventHandler ViewLoaded;
        event EventHandler<TabEventArgs> TabChanged;
        event EventHandler RefreshRequested;
        event EventHandler LogoutRequested;

        // === MÉTODOS DE ACTUALIZACIÓN ===
        void UpdateStatusBar(string user, string role, string plant);
        void UpdateStatus(string message);
        void ShowLoadingSpinner(string message);
        void HideLoadingSpinner();

        // === NAVEGACIÓN ===
        void ShowTab(string tabName);
        void EnableTab(string tabName, bool enabled);
        void RemoveTab(string tabName);

        // === MENSAJES ===
        void ShowMessage(string message, string title, MessageType type);
        bool ShowConfirmation(string message, string title);
    }

    //public enum MessageType
    //{
    //    Information,
    //    Warning,
    //    Error,
    //    Success
    //}

    public class TabEventArgs : EventArgs
    {
        public string TabName { get; set; }
        public int TabIndex { get; set; }
    }
}
