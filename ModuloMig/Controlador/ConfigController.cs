using ModuloMig.Data;
using ModuloMig.Modelo;
using ModuloMig.Servicio;
using ModuloMig.Vista.Interfaz;
using System;
using System.Data;
using System.Windows.Forms;

namespace ModuloMig.Controlador
{
    public class ConfigController
    {
        private readonly IConfigView _view;
        private readonly IDataAccess _dataAccess;
        private DataTable _dtModulesConfig;

        public ConfigController(IConfigView view, IDataAccess dataAccess)
        {
            _view = view;
            _dataAccess = dataAccess;

            _view.NewModuleRequested += OnNewModule;
            _view.EditModuleRequested += OnEditModule;
            _view.DeleteModuleRequested += OnDeleteModule;
        }

        public void LoadConfigData()
        {
            _dtModulesConfig = _dataAccess.GetModules(null);
            _view.LoadModules(_dtModulesConfig);
        }

        private void OnNewModule(object sender, EventArgs e)
        {
            using (var form = new ModuleEditForm(null))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    var module = form.Module;
                    var newRow = _dtModulesConfig.NewRow();

                    // Mapear propiedades...

                    _dtModulesConfig.Rows.Add(newRow);
                    _dataAccess.UpsertModule(newRow);

                    _view.UpdateStatus($"Módulo '{module.Name}' creado");
                    LoadConfigData();
                }
            }
        }

        private void OnEditModule(object sender, ConfigModuleEventArgs e)
        {
            if (e.Module == null) return;
            
            using (var form = new ModuleEditForm(e.Module))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    var module = form.Module;
                    var row = _dtModulesConfig.AsEnumerable()
                        .FirstOrDefault(r => r["ButtonName"].ToString() == e.ButtonName);
                    
                    if (row != null)
                    {
                        row["Name"] = module.Name;
                        row["ExePath"] = module.ExePath;
                        row["WorkingDir"] = module.WorkingDir;
                        row["Arguments"] = module.Arguments;
                        row["RolesMinTypeAut"] = module.RolesMinTypeAut;
                        row["Plant"] = module.Plant;
                        row["RequiresElevation"] = module.RequiresElevation;
                        row["IsTest"] = module.IsTest;
                        
                        _dataAccess.UpsertModule(row);
                        _view.UpdateStatus($"Módulo '{module.Name}' actualizado");
                        LoadConfigData();
                    }
                }
            }
        }

        private void OnDeleteModule(object sender, ConfigModuleEventArgs e)
        {
            if (string.IsNullOrEmpty(e.ButtonName)) return;
            
            var result = MessageBox.Show(
                $"¿Está seguro de eliminar el módulo '{e.Module?.Name}'?",
                "Confirmar Eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);
            
            if (result == DialogResult.Yes)
            {
                try
                {
                    _dataAccess.DeleteModule(e.ButtonName);
                    _view.UpdateStatus($"Módulo eliminado");
                    LoadConfigData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al eliminar módulo: {ex.Message}",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}