using ModuloMig.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace ModuloMig.Servicio
{
    /// <summary>
    /// Gestiona roles y permisos de visibilidad de módulos.
    /// </summary>
    public sealed class RoleManager : IRoleManager
    {
        private static readonly string[] ROLE_NAMES =
        {
            "", "Viewer", "Operator", "Supervisor", "AdminDept", "SysAdmin"
        };

        public string GetRoleName(int typeAut)
        {
            if (typeAut <= 1) return "Viewer";
            if (typeAut == 2) return "Operator";
            if (typeAut == 3) return "Supervisor";
            if (typeAut == 4) return "AdminDept";
            if (typeAut >= 5) return "SysAdmin";

            return "Unknown";
        }

        public void ApplyVisibility(
            TabControl tabMain,
            TabPage tabAdmin,
            TabPage tabConfig,
            int typeAut,
            string empId,
            OverridesStore store,
            IEnumerable<ModuleDef> modules)
        {
            if (tabMain == null) return;

            var tabModulos = tabMain.TabPages.Cast<TabPage>()
                .FirstOrDefault(t => t.Name == "tabModulos");

            var tabModulosTest = tabMain.TabPages.Cast<TabPage>()
                .FirstOrDefault(t => t.Name == "tabModulosTest");

            bool allowAdminConfig = typeAut >= 4;
            bool allowTestTab = HasAccessToAnyTestModule(typeAut, empId, store, modules);

            // PRD: siempre presente si rol >= 1
            EnsureTab(tabMain, tabModulos, shouldBePresent: (typeAut >= 1), desiredIndex: 0);

            // TEST: solo si SysAdmin o tiene override=1 en algún módulo TEST
            EnsureTab(tabMain, tabModulosTest, shouldBePresent: allowTestTab, desiredIndex: 1);

            // Admin/Config: solo si >= 4
            EnsureTab(tabMain, tabAdmin, shouldBePresent: allowAdminConfig, desiredIndex: 2);
            EnsureTab(tabMain, tabConfig, shouldBePresent: allowAdminConfig, desiredIndex: 3);
        }

        private static void EnsureTab(TabControl tabMain, TabPage tab, bool shouldBePresent, int desiredIndex)
        {
            if (tabMain == null || tab == null) return;

            bool isPresent = tabMain.TabPages.Contains(tab);

            if (shouldBePresent)
            {
                if (!isPresent)
                {
                    int idx = Math.Max(0, Math.Min(desiredIndex, tabMain.TabPages.Count));
                    tabMain.TabPages.Insert(idx, tab);
                }
            }
            else
            {
                if (isPresent)
                    tabMain.TabPages.Remove(tab);
            }
        }

        public bool HasAccessToAnyTestModule(int userRole, string empId, OverridesStore store, IEnumerable<ModuleDef> modules)
        {
            if (userRole >= 5) return true;

            if (store?.Items == null || modules == null) return false;

            var ids = new[] { empId, Session.LogonName }
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (ids.Count == 0) return false;

            var testModules = modules.Where(m => m != null && m.IsTest && !string.IsNullOrWhiteSpace(m.ButtonName)).ToList();
            if (testModules.Count == 0) return false;

            foreach (var m in testModules)
            {
                if (!Session.HasAccessToPlant(m.Plant))
                    continue;

                var ov = store.Items.FirstOrDefault(x =>
                    !string.IsNullOrWhiteSpace(x.ButtonName) &&
                    string.Equals(x.ButtonName, m.ButtonName, StringComparison.OrdinalIgnoreCase) &&
                    ids.Any(id => string.Equals(x.EmpId, id, StringComparison.OrdinalIgnoreCase)));

                if (ov?.Override == 1) return true;
            }

            return false;
        }

        public bool CanSeeModule(string buttonName, ModuleDef module, int userRole, string empId, OverridesStore store)
        {
            if (module == null || string.IsNullOrWhiteSpace(buttonName))
                return false;

            // PASO 1: Verificar acceso a planta
            bool hasPlantAccess = Session.HasAccessToPlant(module.Plant);
            if (!hasPlantAccess)
                return false;

            // PASO 2: Si es módulo TEST, validar acceso especial
            if (module.IsTest)
            {
                if (userRole < 5)
                {
                    var testOverride = store?.Items?.FirstOrDefault(x =>
                        string.Equals(x.ButtonName, buttonName, StringComparison.OrdinalIgnoreCase) &&
                        string.Equals(x.EmpId, empId, StringComparison.OrdinalIgnoreCase));

                    if (testOverride?.Override == 1)
                        return true;

                    if (testOverride?.Override == -1)
                        return false;

                    return false;
                }
            }

            // PASO 3: Verificar override para módulos NO-TEST
            var userOverride = store?.Items?.FirstOrDefault(x =>
                string.Equals(x.ButtonName, buttonName, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(x.EmpId, empId, StringComparison.OrdinalIgnoreCase));

            if (userOverride != null)
            {
                if (userOverride.Override == -1)
                    return false;

                if (userOverride.Override == 1)
                    return true;
            }

            // PASO 4: Verificar rol
            return userRole >= module.RolesMinTypeAut;
        }

        public string DiagnoseModuleAccess(string buttonName, ModuleDef module, int userRole, string empId, OverridesStore store)
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine("═══════════════════════════════════════════");
            sb.AppendLine("   DIAGNÓSTICO DE ACCESO A MÓDULO");
            sb.AppendLine("═══════════════════════════════════════════");
            sb.AppendLine($"Módulo: {module?.Name}");
            sb.AppendLine($"Botón: {buttonName}");
            sb.AppendLine($"Usuario: {empId} ({Session.LogonName})");
            sb.AppendLine($"Rol: {userRole} - {GetRoleName(userRole)}");
            sb.AppendLine();

            if (module == null)
            {
                sb.AppendLine("❌ ERROR: Módulo no existe");
                return sb.ToString();
            }

            if (module.IsTest)
            {
                sb.AppendLine("⚠️ MÓDULO DE PRUEBA (TEST)");
                sb.AppendLine("Solo accesible por SysAdmin o con override=1");
                sb.AppendLine();
            }

            // PASO 1: PLANTA
            sb.AppendLine("─────────────────────────────────────────");
            sb.AppendLine("PASO 1: VERIFICAR ACCESO A PLANTA");
            sb.AppendLine("─────────────────────────────────────────");

            bool hasPlantAccess = Session.HasAccessToPlant(module.Plant);
            sb.AppendLine($"Planta del módulo: {module.Plant} ({Session.GetPlantName(module.Plant)})");
            sb.AppendLine($"Usuario {(hasPlantAccess ? "✅ TIENE" : "❌ NO TIENE")} acceso");

            if (!hasPlantAccess)
            {
                sb.AppendLine();
                sb.AppendLine("═══════════════════════════════════════════");
                sb.AppendLine("RESULTADO: ❌ ACCESO DENEGADO (Sin acceso a planta)");
                sb.AppendLine("═══════════════════════════════════════════");
                return sb.ToString();
            }

            // Continue diagnosis...
            bool hasRole = userRole >= module.RolesMinTypeAut;
            sb.AppendLine();
            sb.AppendLine("═══════════════════════════════════════════");
            sb.AppendLine($"RESULTADO: {(hasRole ? "✅ ACCESO CONCEDIDO" : "❌ ACCESO DENEGADO")} (Rol)");
            sb.AppendLine("═══════════════════════════════════════════");

            return sb.ToString();
        }
    }
}
