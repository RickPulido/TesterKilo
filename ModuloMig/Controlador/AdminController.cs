using ModuloMig.Data;
using ModuloMig.Modelo;
using ModuloMig.Servicio;
using ModuloMig.Vista.Interfaz;
using System;
using System.Data;
using System.Linq;

namespace ModuloMig.Controlador
{
    public class AdminController
    {
        private readonly IAdminView _view;
        private readonly IDataAccess _dataAccess;
        private readonly RoleManager _roleManager;

        private DataTable _dtUsers;
        private DataTable _dtModules;
        private OverridesStore _overridesStore;

        public AdminController(
            IAdminView view,
            IDataAccess dataAccess,
            RoleManager roleManager)
        {
            _view = view;
            _dataAccess = dataAccess;
            _roleManager = roleManager;

            SubscribeToEvents();
        }

        private void SubscribeToEvents()
        {
            _view.SaveRequested += OnSaveRequested;
            _view.PlantFilterChanged += OnPlantFilterChanged;
            _view.UserSearchChanged += OnUserSearchChanged;
            _view.ModuleSelected += OnModuleSelected;
        }

        public void LoadAdminData()
        {
            _dtUsers = _dataAccess.GetUsers();
            _dtModules = _dataAccess.GetModules(null);
            _overridesStore = _dataAccess.GetOverrides();

            _view.LoadUsers(_dtUsers);
            _view.LoadModules(_dtModules);

            if (_dtModules.Rows.Count > 0)
            {
                string firstModule = Convert.ToString(
                    _dtModules.Rows[0]["ButtonName"]);
                BuildOverridesFor(firstModule);
            }
        }

        private void BuildOverridesFor(string buttonName)
        {
            var dtOverrides = new DataTable();
            dtOverrides.Columns.Add("USU_UserLog", typeof(string));
            dtOverrides.Columns.Add($"chk_{buttonName}", typeof(bool));

            var users = _dtUsers.AsEnumerable()
                .Select(r => Convert.ToString(r["USU_UserLog"]))
                .Distinct()
                .OrderBy(u => u);

            foreach (string empId in users)
            {
                var row = dtOverrides.NewRow();
                row["USU_UserLog"] = empId;

                int? overrideValue = _overridesStore.Get(buttonName, empId);
                row[$"chk_{buttonName}"] = (overrideValue == 1);

                dtOverrides.Rows.Add(row);
            }

            _view.LoadOverrides(dtOverrides);
        }

        private void OnSaveRequested(object sender, EventArgs e)
        {
            try
            {
                if (_dtUsers.GetChanges() != null)
                {
                    _dataAccess.UpdateUsers(_dtUsers.GetChanges());
                    _dtUsers.AcceptChanges();
                }

                // Guardar overrides si hay cambios
                // ...

                _view.EnableSaveButton(false);
                _view.UpdateStatus("Cambios guardados exitosamente");
            }
            catch (Exception ex)
            {
                _view.ShowMessage($"Error al guardar: {ex.Message}",
                    "Error", MessageType.Error);
            }
        }

        private void OnPlantFilterChanged(object sender, int? plant)
        {
            FilterUsersByPlant(plant);
        }

        private void OnUserSearchChanged(object sender, string searchText)
        {
            ApplyUserSearch(searchText);
        }

        private void OnModuleSelected(object sender, ModuleSelectionEventArgs e)
        {
            BuildOverridesFor(e.ButtonName);
        }

        public void FilterUsersByPlant(int? plant)
        {
            if (!plant.HasValue || plant.Value == 0)
            {
                _view.LoadUsers(_dtUsers);
                return;
            }

            var filtered = _dtUsers.AsEnumerable()
                .Where(r => Convert.ToInt32(r["USU_UserPLant"]) == plant.Value);

            if (filtered.Any())
            {
                _view.LoadUsers(filtered.CopyToDataTable());
            }
            else
            {
                _view.LoadUsers(_dtUsers.Clone());
            }
        }

        private void ApplyUserSearch(string searchText)
        {
            // Lógica de búsqueda
        }

        /// <summary>
        /// Guarda todos los cambios administrativos.
        /// </summary>
        public void SaveAdminChanges()
        {
            try
            {
                if (_dtUsers.GetChanges() != null)
                {
                    _dataAccess.UpdateUsers(_dtUsers.GetChanges());
                    _dtUsers.AcceptChanges();
                }
                _view.UpdateStatus("Cambios guardados exitosamente");
            }
            catch (Exception ex)
            {
                _view.ShowMessage($"Error al guardar: {ex.Message}",
                    "Error", MessageType.Error);
            }
        }
    }
}