using ModuloMig.Data;
using ModuloMig.Modelo;
using ModuloMig.Servicio;
using ModuloMig.Vista.Interfaz;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Windows.Forms;

namespace ModuloMig.Controlador
{
    /// <summary>
    /// Controller refactorizado para MainForm.
    /// NOTE: El código original referenciaba controles UI directamente.
    /// La lógica que accede a controles UI ahora DEBE estar en MainForm.cs.
    /// </summary>
    public class MainController
    {
        #region Campos
        private readonly Form _form;
        private readonly IDataAccess _dataAccess;
        private readonly IModuleService _moduleService;
        private readonly IRoleManager _roleManager;
        private readonly IUIHelpers _uiHelpers;
        private OverridesStore _overrides;
        private DataTable _dtModulesAdmin;
        private DataTable _dtModulesConfig;
        private DataTable _dtUsers;

        private DataTable _dtOverridesView;
        private FavoritesManager _favoritesManager;
        private bool _adminCanEdit = false;
        private List<ModuleDef> _allModules = new List<ModuleDef>();
        private BindingSource _bsUsers = new BindingSource();
        private BindingSource _modulosBinding = new BindingSource();
        #endregion

        #region Propiedades Públicas
        public DataTable DtUsers => _dtUsers;
        public DataTable DtModulesAdmin => _dtModulesAdmin;
        public DataTable DtModulesConfig => _dtModulesConfig;
        public OverridesStore Overrides => _overrides;
        public IDataAccess DataAccess => _dataAccess;
        public IModuleService ModuleService => _moduleService;
        public IRoleManager RoleManager => _roleManager;
        public FavoritesManager FavoritesManager => _favoritesManager;
        public bool AdminCanEdit => _adminCanEdit;
        #endregion

        #region Constructor
        /// <summary>
        /// Constructor simple que acepta un Form (usado por MainForm).
        /// </summary>
        public MainController(Form form)
        {
            _form = form;
            _dataAccess = new SqlDataAccess();
            _moduleService = new ModuleService(_dataAccess);
            _roleManager = new RoleManager();
            _uiHelpers = new UIHelpers();
            _overrides = new OverridesStore();
            _favoritesManager = new FavoritesManager();
        }
        #endregion

        #region Métodos Públicos
        /// <summary>
        /// Método llamado desde MainForm_Load.
        /// </summary>
        public void MainForm_Load()
        {
            try
            {
                _adminCanEdit = Session.TypeAut >= 5;
                _overrides = _dataAccess.GetOverrides();
                _dtUsers = _dataAccess.GetUsers();
                _dtModulesAdmin = _dataAccess.GetModules(null);
                _dtModulesConfig = _dataAccess.GetModules(null);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static readonly string[] ALLOWED_ROOTS =
       (System.Configuration.ConfigurationManager.AppSettings["ALLOWED_ROOTS"] ?? "")
       .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

        /// <summary>
        /// Filtra datos de administración.
        /// </summary>
        public void FilterAdminData()
        {
            // Implementación debe estar en MainForm
        }

        /// <summary>
        /// Aplica filtro de administración con parámetros.
        /// </summary>
        public void ApplyAdminFilter(string searchText, int? plantFilter, BindingSource bsUsers, BindingSource modulosBinding)
        {
            try
            {
                string textoBusqueda = (searchText ?? "").Trim().Replace("'", "''");
                int idPlanta = plantFilter ?? 0;

                if (bsUsers != null)
                {
                    string filtro = "";
                    if (!string.IsNullOrEmpty(textoBusqueda))
                        filtro = $"USU_UserLog LIKE '%{textoBusqueda}%'";

                    if (idPlanta > 0)
                    {
                        if (filtro.Length > 0) filtro += " AND ";
                        filtro += $"USU_UserPLant = {idPlanta}";
                    }

                    bsUsers.Filter = filtro;
                }

                if (modulosBinding != null)
                {
                    if (idPlanta > 0)
                        modulosBinding.Filter = $"Plant = {idPlanta}";
                    else
                        modulosBinding.RemoveFilter();
                }

                Debug.WriteLine($"Filtro Aplicado -> Texto: {textoBusqueda}, PlantaID: {idPlanta}");
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en ApplyAdminFilter: " + ex.Message);
            }
        }

        /// <summary>
        /// Recarga todos los datos.
        /// </summary>
        public void RefreshAll()
        {
            try
            {
                _overrides = _dataAccess.GetOverrides();
                _dtUsers = _dataAccess.GetUsers();
                _dtModulesAdmin = _dataAccess.GetModules(null);
                _dtModulesConfig = _dataAccess.GetModules(null);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en RefreshAll: " + ex.Message);
            }
        }

        /// <summary>
        /// Verifica si el usuario puede ver un módulo.
        /// </summary>
        public bool CanSeeModule(string buttonName, ModuleDef module)
        {
            return _roleManager.CanSeeModule(
                buttonName,
                module,
                Session.TypeAut,
                Session.EmpId ?? Session.LogonName,
                _overrides);
        }

        /// <summary>
        /// Obtener lista de módulos desde caché o desde el servicio.
        /// </summary>
        public DataTable LoadModules(int? plant = null)
        {
            if (ModulesCache.TryGetModules(out var cached))
                return cached;
            
            return _moduleService.LoadModules(plant);
        }

        /// <summary>
        /// Actualiza un módulo.
        /// </summary>
        public void UpsertModule(DataRow row)
        {
            _dataAccess.UpsertModule(row);
        }

        /// <summary>
        /// Elimina un módulo.
        /// </summary>
        public void DeleteModule(string buttonName)
        {
            _dataAccess.DeleteModule(buttonName);
        }

        /// <summary>
        /// Guarda los usuarios modificados.
        /// </summary>
        public void SaveUsers()
        {
            try
            {
                var changes = _dtUsers.GetChanges();
                if (changes != null)
                {
                    _dataAccess.UpdateUsers(changes);
                    _dtUsers.AcceptChanges();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar usuarios: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Cierra la sesión.
        /// </summary>
        public void Logout()
        {
            Session.Clear();
            Application.Restart();
        }

        /// <summary>
        /// Actualiza el estado en la barra de estado.
        /// </summary>
        public void UpdateStatus(string message)
        {
            Debug.WriteLine($"Status: {message}");
            // La UI update debe hacerse desde MainForm
        }

        /// <summary>
        /// Crea un nuevo módulo.
        /// </summary>
        public void CreateModule(ModuleDef module)
        {
            if (module == null)
                throw new ArgumentNullException(nameof(module));

            var newRow = _dtModulesConfig.NewRow();
            newRow["ButtonName"] = module.ButtonName;
            newRow["Name"] = module.Name;
            newRow["ExePath"] = module.ExePath;
            newRow["WorkingDir"] = module.WorkingDir ?? "";
            newRow["IconPath"] = module.IconPath ?? "";
            newRow["Category"] = "";
            newRow["RequiresElevation"] = module.RequiresElevation;
            newRow["RolesMinTypeAut"] = module.RolesMinTypeAut;
            newRow["Plant"] = module.Plant;
            newRow["IsTest"] = module.IsTest;

            _dtModulesConfig.Rows.Add(newRow);
            _dataAccess.UpsertModule(newRow);
        }

        /// <summary>
        /// Actualiza un módulo existente.
        /// </summary>
        public void UpdateModule(ModuleDef module)
        {
            if (module == null)
                throw new ArgumentNullException(nameof(module));

            var row = _dtModulesConfig.AsEnumerable()
                .FirstOrDefault(r => r["ButtonName"].ToString() == module.ButtonName);

            if (row != null)
            {
                row["Name"] = module.Name;
                row["ExePath"] = module.ExePath;
                row["WorkingDir"] = module.WorkingDir ?? "";
                row["IconPath"] = module.IconPath ?? "";
                row["Category"] = "";
                row["RequiresElevation"] = module.RequiresElevation;
                row["RolesMinTypeAut"] = module.RolesMinTypeAut;
                row["Plant"] = module.Plant;
                row["IsTest"] = module.IsTest;

                _dataAccess.UpsertModule(row);
            }
        }

        /// <summary>
        /// Busca módulos por texto.
        /// </summary>
        public void searchModules(string searchText)
        {
            // Implementación de búsqueda - debe ser manejada en MainForm
            Debug.WriteLine($"Searching modules: {searchText}");
        }


        public void SaveAdminChanges(string currentModuleButtonName)
        {
            try
            {
                _dataAccess.SaveAdminChanges(_dtUsers, _dtOverridesView, currentModuleButtonName);
                UpdateStatus("Cambios guardados exitosamente");
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error al guardar cambios: {ex.Message}",
                    "Error", System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Carga los overrides desde la base de datos.
        /// </summary>
        public void LoadOverrides()
        {
            _overrides = _dataAccess.GetOverrides();
        }

        /// <summary>
        /// Carga los favoritos del usuario actual.
        /// </summary>
        public void LoadFavorites()
        {
            _favoritesManager.LoadFavorites(Session.EmpId ?? Session.LogonName);
        }

        /// <summary>
        /// Carga los datos de configuración.
        /// </summary>
        public void LoadConfigData()
        {
            try
            {
                _dtModulesConfig = _dataAccess.GetModules(null);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error al cargar datos de configuración: {ex.Message}");
            }
        }
        #endregion
    }
}
