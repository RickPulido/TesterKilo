using ModuloMig.Data;
using ModuloMig.Modelo;
using ModuloMig.Servicio;
using ModuloMig.Vista.Interfaz;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;

namespace ModuloMig.Controlador
{
    public class ModuleController
    {
        private readonly IModuleView _view;
        private readonly ModuleService _moduleService;
        private readonly RoleManager _roleManager;
        private readonly FavoritesManager _favoritesManager;
        private readonly IDataAccess _dataAccess;

        private List<ModuleDef> _allModules;
        private OverridesStore _overrides;

        public ModuleController(
            IModuleView view,
            ModuleService moduleService,
            RoleManager roleManager,
            FavoritesManager favoritesManager,
            IDataAccess dataAccess)
        {
            _view = view;
            _moduleService = moduleService;
            _roleManager = roleManager;
            _favoritesManager = favoritesManager;
            _dataAccess = dataAccess;

            SubscribeToEvents();
        }

        private void SubscribeToEvents()
        {
            _view.ModuleLaunched += OnModuleLaunched;
            _view.ModuleFavoriteToggled += OnFavoriteToggled;
            _view.SearchTextChanged += OnSearchChanged;
            _view.PlantFilterChanged += OnPlantFilterChanged;
        }


        private static readonly string[] ALLOWED_ROOTS =
        (System.Configuration.ConfigurationManager.AppSettings["ALLOWED_ROOTS"] ?? "")
        .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

        // === MÉTODOS PRINCIPALES ===



        public void LoadModules(int? plantFilter = null)
        {
            // Lógica extraída de MainForm.LoadModules()
            DataTable dt;

            if (ModulesCache.TryGetModules(out dt))
            {
                Debug.WriteLine("✅ Usando módulos precargados");
            }
            else
            {
                dt = _moduleService.LoadModules(plantFilter);
            }

            _allModules = ConvertToModuleList(dt);

            var prdModules = _allModules.Where(m => !m.IsTest).ToList();
            var testModules = _allModules.Where(m => m.IsTest).ToList();

            _view.LoadModules(prdModules, isTestTab: false);
            _view.LoadModules(testModules, isTestTab: true);

            ApplyVisibilityRules();
        }

        public void RefreshModules()
        {
            ModulesCache.Clear();
            _overrides = _dataAccess.GetOverrides();
            LoadModules();
        }

        private void ApplyVisibilityRules()
        {
            foreach (var module in _allModules)
            {
                bool canSee = _roleManager.CanSeeModule(
                    module.ButtonName,
                    module,
                    Session.TypeAut,
                    Session.EmpId ?? Session.LogonName,
                    _overrides
                );

                _view.UpdateModuleVisibility(module.ButtonName, canSee);
            }
        }

        // === EVENT HANDLERS ===

        private void OnModuleLaunched(object sender, ModuleEventArgs e)
        {
            _moduleService.LaunchModule(
                e.ButtonName,
                e.Module,
                e.AsAdmin,
                ALLOWED_ROOTS,
                (msg) => _view.UpdateStatus(msg)
            );
        }

        private void OnFavoriteToggled(object sender, ModuleEventArgs e)
        {
            _favoritesManager.ToggleFavorite(e.ButtonName);
            _view.RefreshFavorites();
        }

        private void OnSearchChanged(object sender, string searchText)
        {
            ApplySearch(searchText);
        }

        private void OnPlantFilterChanged(object sender, int? plant)
        {
            LoadModules(plant);
        }

        // === HELPERS ===

        private List<ModuleDef> ConvertToModuleList(DataTable dt)
        {
            return dt.AsEnumerable()
                .Select(r => new ModuleDef
                {
                    ButtonName = Convert.ToString(r["ButtonName"]),
                    Name = Convert.ToString(r["Name"]),
                    ExePath = Convert.ToString(r["ExePath"]),
                    // ... resto de propiedades
                })
                .ToList();
        }

        private void ApplySearch(string searchText)
        {
            if (string.IsNullOrWhiteSpace(searchText))
            {
                ApplyVisibilityRules();
                return;
            }

            foreach (var module in _allModules)
            {
                bool nameMatch = module.Name.IndexOf(searchText,
                    StringComparison.OrdinalIgnoreCase) >= 0;

                bool canSee = _roleManager.CanSeeModule(
                    module.ButtonName, module, Session.TypeAut,
                    Session.EmpId, _overrides);

                _view.UpdateModuleVisibility(module.ButtonName,
                    nameMatch && canSee);
            }
        }
    }
}
