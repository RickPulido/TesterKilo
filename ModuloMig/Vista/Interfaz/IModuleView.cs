using ModuloMig.Modelo;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModuloMig.Vista.Interfaz
{
    public interface IModuleView
    {
        // === EVENTOS ===
        event EventHandler<ModuleEventArgs> ModuleLaunched;
        event EventHandler<ModuleEventArgs> ModuleFavoriteToggled;
        event EventHandler<string> SearchTextChanged;
        event EventHandler<int?> PlantFilterChanged;

        // === MÉTODOS ===
        void LoadModules(List<ModuleDef> modules, bool isTestTab);
        void ClearModules(bool isTestTab);
        void UpdateModuleVisibility(string buttonName, bool visible);
        void ShowModuleContextMenu(ModuleDef module, Point location);

        void UpdateStatus(string message);


        // === FAVORITOS ===
        void LoadFavorites(List<string> favoriteButtonNames);
        void RefreshFavorites();
    }

    public class ModuleEventArgs : EventArgs
    {
        public string ButtonName { get; set; }
        public ModuleDef Module { get; set; }
        public bool AsAdmin { get; set; }
    }
}
