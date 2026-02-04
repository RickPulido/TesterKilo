using ModuloMig.Controlador;
using ModuloMig.Data;
using ModuloMig.Modelo;
using ModuloMig.Servicio;
using ModuloMig.Vista.Interfaz;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ModuloMig
{
    public partial class MainForm : Form
    {
        #region Fields
        private MainController _mainController;
        private readonly IDataAccess _dataAccess;
        private readonly IModuleService _moduleService;
        private readonly IRoleManager _roleManager;
        private readonly IUIHelpers _uiHelpers;


        private DataTable _dtModulesAdmin;
        private DataTable _dtModulesConfig;
        private DataTable _dtUsers;
        private DataTable _dtOverridesView;
        private readonly ToolTip _toolTips = new ToolTip();
        private OverridesStore _overrides; 
        private bool _adminCanEdit;
        // private DataGridView dgvOverrides;

        // private string[] ALLOWED_ROOTS => ConfigHelper.GetAllowedRoots();

        private static readonly string[] ALLOWED_ROOTS =
    (ConfigurationManager.AppSettings["ALLOWED_ROOTS"] ?? "")
    .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

        private FavoritesManager _favoritesManager;
        private bool _isLoadingFavorites = false;
        private TreeNode _favoritesNode;

        private readonly BindingSource _bsUsers = new BindingSource();
        private readonly BindingSource _modulosBinding = new BindingSource();



        //private static readonly string[] ALLOWED_ROOTS = new string[]
        //{
   
        //    // Esto permite cualquier ruta en estos servidores,
        //    // independientemente de la carpeta (MTY, QRO, TIJ)
    
        //    @"\\USAZR3QITVFE001\",   //  Servidor 1 (TEST)
        //    @"\\USAZR3PITVFE001\",   //  Servidor 2 (PRODUCCION)
    
        //    // ========================================
        //    // RUTAS LOCALES/COMPARTIDAS 
        //    // ========================================
        //    @"\\srv\apps\",
        //    @"C:\Program Files\CorpApps\"
        //};
        #endregion
       private List<ModuleDef> _allModules = new List<ModuleDef>();

        private List<ModuleDef> _plants = new List<ModuleDef>();

        #region Constructor
        public MainForm()
        {
            InitializeComponent();

            _mainController = new MainController(this);
            _dataAccess = new SqlDataAccess();
            _moduleService = new ModuleService(_dataAccess);
            _roleManager = new RoleManager();
            _uiHelpers = new UIHelpers();
            _overrides = new OverridesStore();
            _favoritesManager = new FavoritesManager();

            _adminCanEdit = false;
            _dtModulesConfig = null;
            _favoritesNode = null;
            _adminSplit = null;


            this.Load += MainForm_Load;
           // this.Shown += MainForm_Shown;
           // this.Resize += MainForm_Resize;
            this.FormClosing += MainForm_FormClosing;

            //btnRefreshAll.Click += (s, e) => RefreshAll();
           // var dt = AppCache.Modules ?? _moduleService.LoadModules(null);


            SetupEventHandlers();
            //SetupOverridesGrid();
            ConnectAllButtonEvents();


          

        }
        #endregion
        //public static class AppInitializer
        //{
        //    private static readonly ModuleService _service = new ModuleService();

        //    public static void PreloadModules(int? plant = null)
        //    {
        //        try
        //        {
        //            AppCache.Modules = _service.LoadModules(plant);
        //        }
        //        catch (Exception ex)
        //        {
        //            // Aquí puedes loguear o manejar el error
        //        }
        //    }
        //}
        #region Form Events
        private void MainForm_Load(object sender, EventArgs e)
        {
            _mainController.MainForm_Load();
            // try
            // {
            //     UpdateStatusBar();
            //     _adminCanEdit = Session.TypeAut >= 5;

            //     LoadOverrides();
            //     LoadModules(); 

            //     _roleManager.ApplyVisibility(tabMain, tabAdmin, tabConfig, Session.TypeAut, Session.EmpId ?? Session.LogonName, _overrides, _allModules);

            //     if (Session.TypeAut >= 4)
            //     {
            //         LoadConfigData();
            //     }

            //     LoadFavorites();

            //     if (treeFavoritos != null)
            //     {
            //         treeFavoritos.SelectedNode = null;
            //     }

            //     WireModuleButtons();

            //     UpdateStatus("Sistema listo");
            // }
            // catch (Exception ex)
            // {
            //     MessageBox.Show($"Error al cargar formulario: {ex.Message}\\n\\n{ex.StackTrace}",
            //         "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            // }
        }

        

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                var result = MessageBox.Show("¿Está seguro que desea salir?", "Confirmar",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                e.Cancel = (result != DialogResult.Yes);
            }
        }
        #endregion

        #region Setup Methods
        private void ConnectAllButtonEvents()
        {
            if (btnCerrarSesion != null)
                btnCerrarSesion.Click += (s, e) => Logout();

            if (btnRefreshAll != null)
                btnRefreshAll.Click += (s, e) => RefreshAll();



            if (btnNewModule != null)
                btnNewModule.Click += BtnNewModule_Click;

            if (btnSaveModule != null)
                btnSaveModule.Click += BtnSaveModule_Click;

            if (btnDeleteModule != null)
                btnDeleteModule.Click += BtnDeleteModule_Click;



            if (btnAdminGuardar != null)
            {
                btnAdminGuardar.Enabled = _adminCanEdit;
                btnAdminGuardar.Click += BtnAdminGuardar_Click;
            }

            //if (btnAdminRefrescar != null)
            //    btnAdminRefrescar.Click += (s, e) => LoadAdminData();

            if (cmuAbrir != null)
                cmuAbrir.Click += (s, e) => OpenContextSelected(false);

            if (cmuAbrirAdmin != null)
                cmuAbrirAdmin.Click += (s, e) => OpenContextSelected(true);

            if (cmuCopiarRuta != null)
                cmuCopiarRuta.Click += (s, e) => CopyModulePathFromContext();

            if (cmuVerProp != null)
                cmuVerProp.Click += (s, e) => ShowModulePropertiesFromContext();

            if (cmuVerProp != null)
                cmuVerProp.Click += (s, e) => ShowModulePropertiesFromContext();


            var cmuFavorito = new ToolStripMenuItem("⭐ Agregar/Quitar de Favoritos");
            cmuFavorito.Click += (s, e) => ToggleFavoriteFromContext();
            cmuModulo.Items.Insert(0, cmuFavorito);
            cmuModulo.Items.Insert(1, new ToolStripSeparator());

        }

        private void SetupEventHandlers()
        {
            if (tabMain != null)
                tabMain.Selected += TabMain_Selected;


            //if (txtModulosSearch != null)
            //    txtModulosSearch.TextChanged += (s, e) => ApplySearch(txtModulosSearch.Text, flpModulos);

            //if (btnModulosRefrescar != null)
            //    btnModulosRefrescar.Click += (s, e) => RefreshModules();

            if (treeFavoritos != null)
            {
                treeFavoritos.BeforeSelect += (s, e) =>
                {
                    Debug.WriteLine($"🔍 BeforeSelect: Node={e.Node?.Text}, Action={e.Action}");
                };

                treeFavoritos.AfterSelect += TreeFavoritos_AfterSelect;
            }

            if (dgvModulos != null)
            {
                dgvModulos.SelectionChanged += DgvModulos_SelectionChanged;
                dgvModulos.CellFormatting += DgvModulos_CellFormatting;
                dgvModulos.DataError += (s, e) => e.ThrowException = false;
                _uiHelpers.EnableDgvDoubleBuffer(dgvModulos);

                dgvModulesConfig.RowPrePaint -= DgvModulesConfig_RowPrePaint; // evita doble suscripción
                dgvModulesConfig.RowPrePaint += DgvModulesConfig_RowPrePaint;
                
            }

            if (dgvUsuarios != null)
            {
                dgvUsuarios.CellValueChanged += DgvUsuarios_CellValueChanged;
                dgvUsuarios.CurrentCellDirtyStateChanged += DgvUsuarios_CurrentCellDirtyStateChanged;
                dgvUsuarios.CellEndEdit += DgvUsuarios_CellEndEdit;
                dgvUsuarios.CellContentClick += DgvUsuarios_CellContentClick;
                dgvUsuarios.DataError += (s, e) => e.ThrowException = false;
                _uiHelpers.EnableDgvDoubleBuffer(dgvUsuarios);
            }

            if (dgvModulesConfig != null)
            {
                dgvModulesConfig.SelectionChanged += DgvModulesConfig_SelectionChanged;
                dgvModulesConfig.CellDoubleClick += DgvModulesConfig_CellDoubleClick;
                dgvModulesConfig.DataError += (s, e) => e.ThrowException = false;
                _uiHelpers.EnableDgvDoubleBuffer(dgvModulesConfig);
            }

            //if (chkPlantFilter != null && cboPlantFilter != null)
            //{
            //    chkPlantFilter.CheckedChanged += (s, e) =>
            //    {
            //        cboPlantFilter.Enabled = chkPlantFilter.Checked;
            //        FilterUsersByPlant();
            //    };

            //    cboPlantFilter.SelectedIndexChanged += (s, e) => FilterUsersByPlant();
            //    cboPlantFilter.SelectedValueChanged -= CboPlantFilter_SelectedIndexChanged;
            //    cboPlantFilter.SelectedValueChanged += CboPlantFilter_SelectedIndexChanged;

            //}



            if (chkPlantFilter != null && cboPlantFilter != null)
            {
                // 1. Al activar el checkbox, habilitamos el combo y buscamos
                chkPlantFilter.CheckedChanged += (s, e) =>
                {
                    cboPlantFilter.Enabled = chkPlantFilter.Checked;
                    EjecutarBusquedaAdmin();
                };

                // 2. IMPORTANTE: Conectar el cambio de selección del combo
                // El Designer no tiene esta línea, así que la agregamos aquí por código.
                cboPlantFilter.SelectedIndexChanged -= (s, e) => EjecutarBusquedaAdmin(); // Prevenir duplicados
                cboPlantFilter.SelectedIndexChanged += (s, e) => EjecutarBusquedaAdmin();
            }
            // También el buscador de texto debe llamar a lo mismo
            if (txtSearchAd != null)
            {
                txtSearchAd.TextChanged += (s, e) => EjecutarBusquedaAdmin();
            }
            if (dgvOverrides != null) {
                    dgvOverrides.CurrentCellDirtyStateChanged += DgvOverrides_CurrentCellDirtyStateChanged;
                    dgvOverrides.CellValueChanged += DgvOverrides_CellValueChanged;
                    dgvOverrides.CellFormatting += DgvOverrides_CellFormatting;
                    dgvOverrides.DataError += (s, e) => { e.ThrowException = false; };
            }

            //if (txtModulosTestSearch != null)
            //    txtModulosTestSearch.TextChanged += (s, e) => ApplySearch(txtModulosTestSearch.Text, flpModulosTest);

            //if (btnModulosTestRefrescar != null)
            //    btnModulosTestRefrescar.Click += (s, e) => RefreshModules();
        }

        private void RefreshOverridesForCurrentModule()
        {
            if (dgvModulos?.CurrentRow?.DataBoundItem is DataRowView drv)
            {
                string buttonName = Convert.ToString(drv["ButtonName"]);
                BuildOverridesViewFor(buttonName);
            }
        }

        private void RefreshModulesGrid()
        {
            if (dgvModulos?.CurrentRow?.DataBoundItem is DataRowView drv)
            {
                int plant = Convert.ToInt32(drv["USU_UserPlant"]);

                // Aplicas el filtro en memoria
                _modulosBinding.Filter = $"Plant = {plant}";

                dgvModulos.DataSource = _modulosBinding;

            }
        }
        private void EjecutarBusquedaAdmin()
        {
            _mainController.FilterAdminData();
        }
        private void DgvModulesConfig_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            if (dgvModulesConfig == null || e.RowIndex < 0) return;

            var row = dgvModulesConfig.Rows[e.RowIndex];

            // Asegura que exista la columna
            if (!dgvModulesConfig.Columns.Contains("IsTest")) return;

            bool isTest = false;
            var v = row.Cells["IsTest"].Value;
            if (v != null && v != DBNull.Value)
                bool.TryParse(v.ToString(), out isTest);

            if (isTest)
            {
                // ✅ ámbar suave
                var amber = Color.FromArgb(255, 245, 200);

                row.DefaultCellStyle.BackColor = amber;
                row.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 230, 160);
                row.DefaultCellStyle.ForeColor = Color.Black;
                row.DefaultCellStyle.SelectionForeColor = Color.Black;
            }
            else
            {
                // ✅ opcional: reseteo para no “arrastrar” estilo si cambia IsTest
                row.DefaultCellStyle.BackColor = dgvModulesConfig.DefaultCellStyle.BackColor;
                row.DefaultCellStyle.SelectionBackColor = dgvModulesConfig.DefaultCellStyle.SelectionBackColor;
                row.DefaultCellStyle.ForeColor = dgvModulesConfig.DefaultCellStyle.ForeColor;
                row.DefaultCellStyle.SelectionForeColor = dgvModulesConfig.DefaultCellStyle.SelectionForeColor;
            }
        }

        private void TreeFavoritos_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (_isLoadingFavorites)
            {
                Debug.WriteLine("⚠️ Evento AfterSelect ignorado: Cargando favoritos");
                return;
            }

           
            if (e.Action != TreeViewAction.ByMouse && e.Action != TreeViewAction.ByKeyboard)
            {
                Debug.WriteLine($"⚠️ Evento AfterSelect ignorado: Action={e.Action}");
                return;
            }

            if (e.Node?.Tag is string buttonName)
            {
                Debug.WriteLine($"✅ Lanzando favorito desde TreeView: {buttonName}");
                LaunchFavoriteModule(buttonName);
            }
            else
            {
                Debug.WriteLine("⚠️ Nodo seleccionado no tiene módulo asociado");
            }
        }


        private void ToggleFavoriteFromContext()
        {
            if (cmuModulo?.SourceControl is Control ctrl && ctrl.Tag is ModuleDef m)
            {
                _favoritesManager.ToggleFavorite(ctrl.Name);

                bool isFav = _favoritesManager.IsFavorite(ctrl.Name);

                UpdateStatus(isFav ? $"'{m.Name}' agregado a favoritos" : $"'{m.Name}' removido de favoritos");

                RefreshFavorites();
            }
        }

        private void DgvUsuarios_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            var columnName = dgvUsuarios.Columns[e.ColumnIndex].Name;

            if (columnName == "MTY_Access" || columnName == "QRO_Access" || columnName == "TIJ_Access")
            {
                try
                {
                    var currentCell = dgvUsuarios[e.ColumnIndex, e.RowIndex];
                    var currentValue = currentCell.Value;

                    bool newValue;
                    if (currentValue == null || currentValue == DBNull.Value)
                    {
                        newValue = true;  
                    }
                    else
                    {
                        newValue = !Convert.ToBoolean(currentValue);
                    }

                    currentCell.Value = newValue;

                    dgvUsuarios.CommitEdit(DataGridViewDataErrorContexts.Commit);

                    dgvUsuarios.RefreshEdit();

                    UpdateStatus($" Acceso a {columnName.Replace("_Access", "")} modificado - Presione GUARDAR para aplicar");

                    if (btnAdminGuardar != null && _adminCanEdit)
                    {
                        btnAdminGuardar.Enabled = true;
                        btnAdminGuardar.BackColor = Color.FromArgb(255, 235, 180);
                    }

                    Debug.WriteLine($"Checkbox {columnName} cambiado a: {newValue} para fila {e.RowIndex}");
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($" Error en CellContentClick: {ex.Message}");
                    MessageBox.Show($"Error al cambiar checkbox: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void DgvUsuarios_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvUsuarios.IsCurrentCellDirty)
            {
                dgvUsuarios.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void DgvUsuarios_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            try
            {
                UpdateStatus(" Cambios sin guardar - Presione GUARDAR para aplicar");

                if (btnAdminGuardar != null && _adminCanEdit)
                {
                    btnAdminGuardar.Enabled = true;
                    btnAdminGuardar.BackColor = Color.FromArgb(255, 235, 180); 
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error en CellValueChanged: {ex.Message}");
            }
        }


        private void BtnDiagnosticar_Click(object sender, EventArgs e)
        {
            if (dgvModulos?.CurrentRow?.DataBoundItem is DataRowView drv)
            {
                try
                {
                    string buttonName = Convert.ToString(drv["ButtonName"]);

                    var module = new ModuleDef
                    {
                        ButtonName = buttonName,
                        Name = Convert.ToString(drv["Name"]),
                        RolesMinTypeAut = Convert.ToInt32(drv["RolesMinTypeAut"]),
                        Plant = Convert.ToInt32(drv["Plant"])
                    };

                    string diagnostico = _roleManager.DiagnoseModuleAccess(
                        buttonName,
                        module,
                        Session.TypeAut,
                        Session.EmpId,
                        _overrides
                    );

                    var formDiag = new Form
                    {
                        Text = "Diagnóstico de Acceso",
                        Size = new System.Drawing.Size(600, 500),
                        StartPosition = FormStartPosition.CenterParent,
                        FormBorderStyle = FormBorderStyle.SizableToolWindow
                    };

                    var txtDiag = new TextBox
                    {
                        Multiline = true,
                        ReadOnly = true,
                        ScrollBars = ScrollBars.Vertical,
                        Dock = DockStyle.Fill,
                        Font = new System.Drawing.Font("Consolas", 9F),
                        Text = diagnostico
                    };

                    formDiag.Controls.Add(txtDiag);
                    formDiag.ShowDialog(this);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error en diagnóstico: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Seleccione un módulo primero", "Información",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private SplitContainer _adminSplit; // opcional para reutilizar

        //private void SetupOverridesGrid()
        //{
        //    if (dgvOverrides != null) return;

        //    dgvOverrides = new DataGridView
        //    {
        //        Name = "dgvOverrides",
        //        AutoGenerateColumns = true,
        //        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None,
        //        AllowUserToAddRows = false,
        //        AllowUserToDeleteRows = false,
        //        ReadOnly = false,
        //        RowHeadersVisible = false,
        //        SelectionMode = DataGridViewSelectionMode.CellSelect,
        //        MultiSelect = false,
        //        Dock = DockStyle.Fill,
        //        BackgroundColor = SystemColors.Window,
        //        BorderStyle = BorderStyle.None,
        //        EditMode = DataGridViewEditMode.EditOnEnter
        //    };

        //    dgvOverrides.CurrentCellDirtyStateChanged += DgvOverrides_CurrentCellDirtyStateChanged;
        //    dgvOverrides.CellValueChanged += DgvOverrides_CellValueChanged;
        //    dgvOverrides.CellFormatting += DgvOverrides_CellFormatting;
        //    dgvOverrides.DataError += (s, e) => { e.ThrowException = false; };

        //    _uiHelpers.EnableDgvDoubleBuffer(dgvOverrides);

        //    if (rightAdmin == null || dgvModulos == null) return;

        //    rightAdmin.Controls.Clear();

        //    // ✅ IMPORTANTE: NO setear Panel1MinSize/Panel2MinSize aquí (provoca crash)
        //    var splitContainer = new SplitContainer
        //    {
        //        Dock = DockStyle.Fill,
        //        Orientation = Orientation.Horizontal,
        //        SplitterWidth = 6
        //    };

        //    _adminSplit = splitContainer;

        //    // Panel 1
        //    splitContainer.Panel1.Controls.Add(dgvModulos);
        //    dgvModulos.Dock = DockStyle.Fill;

        //    // Panel 2
        //    var lblOverrides = new Label
        //    {
        //        Text = " Permisos Personalizados por Usuario",
        //        Dock = DockStyle.Top,
        //        Height = 28,
        //        TextAlign = ContentAlignment.MiddleLeft,
        //        Font = new Font("Segoe UI", 9F, FontStyle.Bold),
        //        Padding = new Padding(8, 0, 0, 0),
        //        BackColor = SystemColors.Control
        //    };

        //    splitContainer.Panel2.Controls.Add(dgvOverrides);
        //    splitContainer.Panel2.Controls.Add(lblOverrides);

        //    rightAdmin.Controls.Add(splitContainer);

        //    // ✅ Aplicar min sizes + splitter distance SOLO cuando ya tenga tamaño
        //    void ApplyLayoutSafe()
        //    {
        //        if (splitContainer.IsDisposed) return;

        //        int total = splitContainer.Orientation == Orientation.Horizontal
        //            ? splitContainer.Height
        //            : splitContainer.Width;

        //        if (total <= 0) return;

        //        // Queremos min ~180 pero si no cabe, bajarlo a lo que sí cabe
        //        int maxMin = Math.Max(0, (total - splitContainer.SplitterWidth) / 2 - 20);
        //        int minSize = Math.Min(180, maxMin);

        //        // 1) Setear mins (ya calculados para que quepan)
        //        splitContainer.Panel1MinSize = minSize;
        //        splitContainer.Panel2MinSize = minSize;

        //        // 2) Setear splitterDistance clamped
        //        int desired = (int)(total * 0.55);
        //        splitContainer.SplitterDistance = ClampSplitterDistance(splitContainer, desired);
        //    }

        //    // Se ejecuta al crear handle y también cuando ya tenga tamaño real
        //    splitContainer.HandleCreated += (s, e) =>
        //        splitContainer.BeginInvoke(new Action(ApplyLayoutSafe));

        //    splitContainer.SizeChanged += (s, e) =>
        //    {
        //        // Re-aplicar si cambia tamaño (seguro y no crashea)
        //        if (splitContainer.IsHandleCreated)
        //            ApplyLayoutSafe();
        //    };
        //}

        public static class ConfigHelper
        {
            public static string[] GetAllowedRoots()
            {
                string roots = ConfigurationManager.AppSettings["ALLOWED_ROOTS"];
                if (string.IsNullOrEmpty(roots))
                    return new string[0];

                return roots.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            }

            public static void SaveAllowedRoots(string[] roots)
            {
                var config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
                config.AppSettings.Settings["ALLOWED_ROOTS"].Value = string.Join(",", roots);
                config.Save(ConfigurationSaveMode.Modified);
                ConfigurationManager.RefreshSection("appSettings");
            }
        }



        #endregion


        #region Favoritos
        private void RefreshFavorites()
        {
            LoadFavorites();
            if (_favoritesNode == null) return;

            _favoritesNode.Nodes.Clear();

            var favorites = _favoritesManager.GetFavorites();

            foreach (string buttonName in favorites)
            {
                Control moduleControl = FindModuleControl(buttonName);

                if (moduleControl?.Tag is ModuleDef module)
                {
                    var favNode = new TreeNode(module.Name) { Tag = buttonName };
                    _favoritesNode.Nodes.Add(favNode);
                }
            }
        }

        private Control FindModuleControl(string buttonName)
        {
            foreach (Control ctrl in flpModulos.Controls)
            {
                if (ctrl.Name == buttonName)
                    return ctrl;
            }

            // ========================================
            // panel TEST
            // ========================================
            if (flpModulosTest != null)
            {
                foreach (Control ctrl in flpModulosTest.Controls)
                {
                    if (ctrl.Name == buttonName)
                        return ctrl;
                }
            }

            return null;
        }

        private void LaunchFavoriteModule(string buttonName)
        {
            Control moduleControl = FindModuleControl(buttonName);

            if (moduleControl?.Tag is ModuleDef module)
            {
                _moduleService.LaunchModule(buttonName, module, false, ALLOWED_ROOTS, UpdateStatus);
            }
        }
        #endregion

        #region Tab Navigation
        private void TabMain_Selected(object sender, TabControlEventArgs e)
        {
            if (e.TabPage == tabAdmin)
                LoadAdminData();
            else if (e.TabPage == tabConfig)
                LoadConfigData();
        }

        private void ShowConfigTab()
        {
            if (Session.TypeAut >= 4)
            {
                tabMain.SelectedTab = tabConfig;
                LoadConfigData();
            }
            else
            {
                MessageBox.Show("No tiene permisos para acceder a configuración.",
                    "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        #endregion
        //private bool ShouldShowTestTab()
        //{
        //    // SysAdmin siempre
        //    if (Session.TypeAut >= 5) return true;

        //    string empId = Session.EmpId ?? Session.LogonName;
        //    if (string.IsNullOrWhiteSpace(empId)) return false;

        //    // ¿Tiene override=1 en algún módulo marcado IsTest?
        //    foreach (var m in _allModules.Where(x => x.IsTest))
        //    {
        //        if (_overrides.Get(m.ButtonName, empId) == 1)
        //            return true;
        //    }

        //    return false;
        //}


        #region Module Management
        //public void LoadModules()
        //{
        //    LoadingSpinner spinner = null;
        //    try
        //    {
        //        spinner = ShowLoadingSpinner("Cargando módulos...");

        //        int? plant = cboPlantFilter?.SelectedValue as int?;
        //        var dt = _moduleService.LoadModules(plant);


        //        // 1) Construir lista completa para reglas de visibilidad de tabs
        //        _allModules = dt.AsEnumerable()
        //     .Select(r => new ModuleDef
        //     {
        //         ButtonName = Convert.ToString(r["ButtonName"]),
        //         Name = Convert.ToString(r["Name"]),
        //         ExePath = Convert.ToString(r["ExePath"]),
        //         Arguments = dt.Columns.Contains("Arguments") ? Convert.ToString(r["Arguments"]) : "",
        //         WorkingDir = Convert.ToString(r["WorkingDir"]),
        //         IconPath = Convert.ToString(r["IconPath"]),
        //         RequiresElevation = r["RequiresElevation"] != DBNull.Value && Convert.ToBoolean(r["RequiresElevation"]),
        //         RolesMinTypeAut = r["RolesMinTypeAut"] == DBNull.Value ? 1 : Convert.ToInt32(r["RolesMinTypeAut"]),
        //         Plant = r["Plant"] == DBNull.Value ? 1 : Convert.ToInt32(r["Plant"]),
        //         IsTest = r["IsTest"] != DBNull.Value && Convert.ToBoolean(r["IsTest"]),
        //     })
        //     .ToList();


        //        // ========================================
        //        // Cargar módulos PRD (IsTest = false)
        //        // ========================================
        //        if (flpModulos != null)
        //        {
        //            var prdRows = dt.AsEnumerable()
        //                .Where(r => r["IsTest"] == DBNull.Value || Convert.ToBoolean(r["IsTest"]) == false);

        //            if (prdRows.Any())
        //            {
        //                var dtPRD = prdRows.CopyToDataTable();

        //                _moduleService.PaintButtons(
        //                    dtPRD,
        //                    flpModulos,
        //                    null,
        //                    cmuModulo,
        //                    _toolTips,
        //                    (btnName, module) => _roleManager.CanSeeModule(
        //                        btnName,
        //                        module,
        //                        Session.TypeAut,
        //                        Session.EmpId ?? Session.LogonName,
        //                        _overrides
        //                    )
        //                );
        //            }
        //        }

        //        // ========================================
        //        // ✅ CORREGIDO: Cargar TODOS los módulos TEST
        //        // (La visibilidad se controla por override en CanSeeModule)
        //        // ========================================
        //        // ========================================
        //        // Cargar módulos TEST (IsTest = true)
        //        // ========================================
        //        if (flpModulosTest != null)
        //        {
        //           // tabModulosTest.Visible = ShouldShowTestTab();

        //            var testRows = dt.AsEnumerable()
        //                .Where(r => r["IsTest"] != DBNull.Value && Convert.ToBoolean(r["IsTest"]));

        //            if (testRows.Any())
        //            {
        //                var dtTEST = testRows.CopyToDataTable();

        //                _moduleService.PaintButtons(
        //                    dtTEST,
        //                    flpModulosTest,
        //                    null,
        //                    cmuModulo,
        //                    _toolTips,
        //                    (btnName, module) => _roleManager.CanSeeModule(
        //                        btnName,
        //                        module,
        //                        Session.TypeAut,
        //                        Session.EmpId ?? Session.LogonName,
        //                        _overrides
        //                    )
        //                );
        //            }
        //            else
        //            {
        //                if (!tabModulosTest.Visible && flpModulosTest != null)

        //                    flpModulosTest.Controls.Clear();
        //            }


        //            // Aplicar búsqueda si hay texto
        //            //if (!string.IsNullOrEmpty(txtModulosTestSearch?.Text))
        //            //    ApplySearch(txtModulosTestSearch.Text, flpModulosTest);
        //        }


        //        //  HideLoadingSpinner(spinner);
        //        UpdateStatus("Módulos cargados correctamente");
        //    }
        //    catch (Exception ex)
        //    {
        //       //e HideLoadingSpinner(spinner);
        //        MessageBox.Show($"Error cargando módulos: {ex.Message}", "Error",
        //            MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }
        //    finally
        //    {
        //        HideLoadingSpinner(spinner);
        //    }

        //}

        public void LoadModules()
        {
            _mainController.LoadModules();
        }

        private void RefreshModules()
        {
            LoadModules();

            // Muy importante: volver a aplicar reglas de visibilidad de pestañas
            _roleManager.ApplyVisibility(
                tabMain,
                tabAdmin,
                tabConfig,
                Session.TypeAut,
                Session.EmpId ?? Session.LogonName,
                _overrides,
                _allModules
            );

            // Opcional: si la pestaña TEST quedó visible pero no hay botones, ocultarla
            if (tabModulosTest != null && flpModulosTest?.Controls.Count == 0 && Session.TypeAut < 5)
                tabModulosTest.Visible = false;
        }

        private void WireModuleButtons()
        {
            _moduleService.WireButtons(flpModulos, null, ModuleButton_Click);

            if (flpModulosTest != null)
            {
                _moduleService.WireButtons(flpModulosTest, null, ModuleButton_Click);
            }
        }

        private void ModuleButton_Click(object sender, EventArgs e)
        {
            if (sender is Control ctrl && ctrl.Tag is ModuleDef m)
            {
                _moduleService.LaunchModule(ctrl.Name, m, false, ALLOWED_ROOTS, UpdateStatus);
            }
        }
        #endregion

        #region TabConfig - Module Configuration
        private void LoadConfigData()
        {
        _mainController.LoadConfigData();
        }

        private void ConfigureModulesConfigGrid()
        {
            if (dgvModulesConfig == null || dgvModulesConfig.Columns.Count == 0) return;

            try
            {
                var columns = new System.Collections.Generic.Dictionary<string, string>
                {
                    { "ButtonName", "Nombre Botón" },
                    { "Name", "Nombre Módulo" },
                   // { "ExePath", "Ruta Ejecutable" },
                   // { "WorkingDir", "Directorio Trabajo" },
                 //   { "IconPath", "Ruta Icono" },
                    { "IsTest", "TEST" },  
                    { "RequiresElevation", "Requiere Admin" },
                    { "RolesMinTypeAut", "Rol Mínimo" },
                    { "Plant", "Planta" }
                };

                foreach (var col in columns)
                {
                    if (dgvModulesConfig.Columns[col.Key] != null)
                    {
                        dgvModulesConfig.Columns[col.Key].HeaderText = col.Value;
                    }
                }

                if (dgvModulesConfig.Columns["CreatedDate"] != null)
                    dgvModulesConfig.Columns["CreatedDate"].Visible = false;

                if (dgvModulesConfig.Columns["Category"] != null)
                    dgvModulesConfig.Columns["Category"].Visible = false; // ✅ ocultar categoría
                if (dgvModulesConfig.Columns["ExePath"] != null)
                {
                    dgvModulesConfig.Columns["ExePath"].Visible = false;
                }
                if (dgvModulesConfig.Columns["WorkingDir"] != null)
                {
                    dgvModulesConfig.Columns["WorkingDir"].Visible = false;
                }
                if(dgvModulesConfig.Columns["IconPath"] != null)
                {
                    dgvModulesConfig.Columns["IconPath"].Visible = false;
                }

                if (dgvModulesConfig.IsHandleCreated && dgvModulesConfig.Visible)
                {
                    AjustarAnchosModulosConfig();
                }
                else
                {
                    dgvModulesConfig.HandleCreated += (s, e) =>
                        dgvModulesConfig.BeginInvoke(new Action(AjustarAnchosModulosConfig));

                    dgvModulesConfig.VisibleChanged += (s, e) =>
                    {
                        if (dgvModulesConfig.Visible)
                            dgvModulesConfig.BeginInvoke(new Action(AjustarAnchosModulosConfig));
                    };
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error configurando grid de módulos config: {ex.Message}");
            }
        }

        private static int ClampSplitterDistance(SplitContainer sc, int desired)
        {
            // sc.Orientation Horizontal => se usa Height; Vertical => Width
            int total = sc.Orientation == Orientation.Horizontal ? sc.Height : sc.Width;

            // rango permitido
            int min = sc.Panel1MinSize;
            int max = total - sc.Panel2MinSize - sc.SplitterWidth;

            if (max < min) max = min; // evita negativos cuando aún no está bien medido
            if (desired < min) return min;
            if (desired > max) return max;
            return desired;
        }


        private void AjustarAnchosModulosConfig()
        {
            if (dgvModulesConfig == null || !dgvModulesConfig.IsHandleCreated) return;

            try
            {
                dgvModulesConfig.SuspendLayout();

                var widths = new System.Collections.Generic.Dictionary<string, int>
                {
                    { "ButtonName", 120 },
                    { "Name", 150 },
                  //  { "ExePath", 300 },
                  //  { "WorkingDir", 250 },
                  //  { "IconPath", 250 },
                    { "IsTest", 60 },  
                    { "RequiresElevation", 80 },
                    { "RolesMinTypeAut", 80 },
                    { "Plant", 60 }
                };

                foreach (var kvp in widths)
                {
                    if (dgvModulesConfig.Columns[kvp.Key] != null)
                    {
                        dgvModulesConfig.Columns[kvp.Key].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                        dgvModulesConfig.Columns[kvp.Key].Width = kvp.Value;
                    }
                }

                dgvModulesConfig.ResumeLayout();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error ajustando anchos de columnas config: {ex.Message}");
            }
        }

        private void BtnNewModule_Click(object sender, EventArgs e)
        {
            using (var form = new ModuleEditForm(null))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    var module = form.Module;
                    _mainController.CreateModule(module);
                    UpdateStatus($"Módulo '{module.Name}' creado");
                    RefreshAll();
                }
            }
        }

        private void BtnSaveModule_Click(object sender, EventArgs e)
        {
            if (dgvModulesConfig?.CurrentRow?.DataBoundItem is DataRowView drv)
            {
                EditSelectedModule();
            }
        }

        private void BtnDeleteModule_Click(object sender, EventArgs e)
        {
            if (dgvModulesConfig?.CurrentRow?.DataBoundItem is DataRowView drv)
            {
                string buttonName = Convert.ToString(drv["ButtonName"]);
                string moduleName = Convert.ToString(drv["Name"]);

                var result = MessageBox.Show(
                    $"¿Está seguro de eliminar el módulo '{moduleName}'?",
                    "Confirmar Eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        _dataAccess.DeleteModule(buttonName);
                        UpdateStatus("Módulo eliminado");
                        RefreshAll();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al eliminar módulo: {ex.Message}",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void DgvModulesConfig_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                EditSelectedModule();
            }
        }

        private void DgvModulesConfig_SelectionChanged(object sender, EventArgs e)
        {
            bool hasSelection = dgvModulesConfig?.CurrentRow != null;
            if (btnSaveModule != null)
                btnSaveModule.Enabled = hasSelection && Session.TypeAut >= 5;
            if (btnDeleteModule != null)
                btnDeleteModule.Enabled = hasSelection && Session.TypeAut >= 5;
        }

        private void EditSelectedModule()
        {
            var drv = dgvModulesConfig?.CurrentRow?.DataBoundItem as DataRowView;
            if (drv == null) return;

            try
            {
                var module = new ModuleDef
                {
                    ButtonName = Convert.ToString(drv["ButtonName"]),
                    Name = Convert.ToString(drv["Name"]),
                    ExePath = Convert.ToString(drv["ExePath"]),
                    WorkingDir = Convert.ToString(drv["WorkingDir"]),
                    IconPath = Convert.ToString(drv["IconPath"]),
                    Category = "",  // ✅ Ya no se usa
                    RequiresElevation = drv["RequiresElevation"] != DBNull.Value &&
                       Convert.ToBoolean(drv["RequiresElevation"]),
                    RolesMinTypeAut = drv["RolesMinTypeAut"] == DBNull.Value ? 1 :
                     Convert.ToInt32(drv["RolesMinTypeAut"]),
                    Plant = drv["Plant"] == DBNull.Value ? 1 : Convert.ToInt32(drv["Plant"]),
                    IsTest = drv["IsTest"] != DBNull.Value && Convert.ToBoolean(drv["IsTest"])  
                };

                using (var form = new ModuleEditForm(module))
                {
                    if (form.ShowDialog(this) == DialogResult.OK)
                    {
                        drv["Name"] = form.Module.Name;
                        drv["ExePath"] = form.Module.ExePath;
                        drv["WorkingDir"] = form.Module.WorkingDir ?? "";
                        drv["IconPath"] = form.Module.IconPath ?? "";
                        drv["Category"] = "";  
                        drv["RequiresElevation"] = form.Module.RequiresElevation;
                        drv["RolesMinTypeAut"] = form.Module.RolesMinTypeAut;
                        drv["Plant"] = form.Module.Plant;
                        drv["IsTest"] = form.Module.IsTest;  

                        _dataAccess.UpsertModule(drv.Row);

                        UpdateStatus($"Módulo '{form.Module.Name}' actualizado");
                        RefreshAll();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al editar módulo: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void SaveAllConfigChanges()
        {
            try
            {
                if (_dtModulesConfig?.GetChanges() != null)
                {
                    foreach (DataRow row in _dtModulesConfig.GetChanges().Rows)
                    {
                        if (row.RowState != DataRowState.Deleted)
                        {
                            _dataAccess.UpsertModule(row);
                        }
                    }

                    _dtModulesConfig.AcceptChanges();
                    UpdateStatus("Configuración guardada exitosamente");
                    RefreshAll();
                }
                else
                {
                    MessageBox.Show("No hay cambios pendientes para guardar.",
                        "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar configuración: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        #region TabAdmin - Users and Overrides
        private void LoadAdminData()
        {
            if (Session.TypeAut < 4) return;

            try
            {
                this.Cursor = Cursors.WaitCursor;

                if (grpRoles != null && barFiltroPlanta != null && dgvUsuarios != null)
                {
                    grpRoles.SuspendLayout();

                    grpRoles.Controls.Clear();

                    barFiltroPlanta.Dock = DockStyle.Top;
                    barFiltroPlanta.Height = 40;

                    dgvUsuarios.Dock = DockStyle.Fill;

                    grpRoles.Controls.Add(dgvUsuarios);      
                    grpRoles.Controls.Add(barFiltroPlanta);  

                    grpRoles.ResumeLayout();
                }

                if (dgvUsuarios.Columns.Contains("MTY_Access"))
                    dgvUsuarios.Columns["MTY_Access"].ReadOnly = false;

                if (dgvUsuarios.Columns.Contains("QRO_Access"))
                    dgvUsuarios.Columns["QRO_Access"].ReadOnly = false;

                if (dgvUsuarios.Columns.Contains("TIJ_Access"))
                    dgvUsuarios.Columns["TIJ_Access"].ReadOnly = false;

                Debug.WriteLine("✅ LoadAdminData: Forzado ReadOnly=false en checkboxes");

                _dtModulesAdmin = _dataAccess.GetModules(null);
                dgvModulos.DataSource = _dtModulesAdmin;
                dgvModulos.ReadOnly = true;
                ConfigureModulesAdminGrid();

                _dtUsers = _dataAccess.GetUsers();

                _bsUsers.DataSource = _dtUsers.DefaultView;  // ✅ no copia, mantiene edición/guardado
                dgvUsuarios.DataSource = _bsUsers;

                ConfigureUsersGrid();
                


                //dgvModulos.DataSource = _dtModulesAdmin;  
                //dgvModulos.ReadOnly = true;
                ConfigureModulesAdminGrid();

               

                if (btnAdminGuardar != null)
                {
                    btnAdminGuardar.Enabled = _adminCanEdit;
                }

                LoadPlantFilter();

                if (dgvModulos.Rows.Count > 0)
                {
                    dgvModulos.Rows[0].Selected = true;
                    var drv = dgvModulos.Rows[0].DataBoundItem as DataRowView;
                    
                    if (drv != null)
                    {
                        string buttonName = Convert.ToString(drv["ButtonName"]);
                        BuildOverridesViewFor(buttonName);
                    }
                }

                UpdateStatus("Datos de administración cargados");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos de administración: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        private void ConfigureModulesAdminGrid()
        {
            if (dgvModulos == null || dgvModulos.Columns.Count == 0) return;

            try
            {
                // ✅ Mostrar solo estas columnas (Category fuera)
                var visibleColumns = new[] { "Name", "RolesMinTypeAut" , "Plant"};

                foreach (DataGridViewColumn col in dgvModulos.Columns)
                {
                    // Ojo: algunos grids usan Name en lugar de DataPropertyName.
                    // Aquí validamos por ambos.
                    bool show =
                        visibleColumns.Contains(col.DataPropertyName) || visibleColumns.Contains(col.Name);

                    col.Visible = show;

                    if (show)
                    {
                        var key = !string.IsNullOrWhiteSpace(col.DataPropertyName) ? col.DataPropertyName : col.Name;

                        switch (key)
                        {
                            case "Name":
                                col.HeaderText = "Nombre Módulo";
                                break;
                            case "RolesMinTypeAut":
                                col.HeaderText = "Rol Mínimo";
                                break;
                            case "Plant":
                                col.HeaderText = "planta";
                                break;
                        }
                    }
                }

                dgvModulos.CellFormatting -= DgvModulos_CellFormatting;
                dgvModulos.CellFormatting += DgvModulos_CellFormatting;
                // ✅ Pintar filas TEST en ámbar (suscribir una sola vez)
                dgvModulos.RowPrePaint -= DgvModulos_RowPrePaint;
                dgvModulos.RowPrePaint += DgvModulos_RowPrePaint;
                //filtrocbo
                //cboPlantFilter.SelectedIndexChanged -= CboPlantFilter_SelectedIndexChanged;
                cboPlantFilter.SelectedValueChanged -= CboPlantFilter_SelectedIndexChanged;
                cboPlantFilter.SelectedValueChanged += CboPlantFilter_SelectedIndexChanged;

                //ApplyPlantFilter();

                if (dgvModulos.IsHandleCreated && dgvModulos.Visible)
                {
                    AjustarAnchosModulosAdmin();
                }
                else
                {
                    dgvModulos.HandleCreated += (s, e) =>
                        dgvModulos.BeginInvoke(new Action(AjustarAnchosModulosAdmin));

                    dgvModulos.VisibleChanged += (s, e) =>
                    {
                        if (dgvModulos.Visible)
                            dgvModulos.BeginInvoke(new Action(AjustarAnchosModulosAdmin));
                    };
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error configurando grid de módulos admin: {ex.Message}");
            }
        }

        private void CboPlantFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_modulosBinding == null) return;
            if (cboPlantFilter.SelectedItem == null) return;

            // Igual lógica que tienes en el evento
            var selected = cboPlantFilter.SelectedItem;  // ya es el objeto anónimo
            var valueProp = selected.GetType().GetProperty("Value");
            if (valueProp == null) return;

            int plantValue = (int)valueProp.GetValue(selected);

            if (plantValue == 0)
            {
                _modulosBinding.RemoveFilter();
            }
            else
            {
                _modulosBinding.Filter = $"Plant = {plantValue}";
            }

            // Opcional: forzar refresco visual inmediato
            dgvModulos.Refresh();
        }
        //private void ApplyPlantFilter()
        //{
        //    if (_modulosBinding == null) return;
        //    if (cboPlantFilter.SelectedItem == null) return;

        //    // Igual lógica que tienes en el evento
        //    var selected = cboPlantFilter.SelectedItem;  // ya es el objeto anónimo
        //    var valueProp = selected.GetType().GetProperty("Value");
        //    if (valueProp == null) return;

        //    int plantValue = (int)valueProp.GetValue(selected);

        //    if (plantValue == 0)
        //    {
        //        _modulosBinding.RemoveFilter();
        //    }
        //    else
        //    {
        //        _modulosBinding.Filter = $"Plant = {plantValue}";
        //    }

        //    // Opcional: forzar refresco visual inmediato
        //    dgvModulos.Refresh();
        //}
        private void DgvModulos_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            if (dgvModulos == null || e.RowIndex < 0) return;

            // Buscar columna IsTest por Name o DataPropertyName (robusto)
            var isTestCol = dgvModulos.Columns
                .Cast<DataGridViewColumn>()
                .FirstOrDefault(c =>
                    string.Equals(c.Name, "IsTest", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(c.DataPropertyName, "IsTest", StringComparison.OrdinalIgnoreCase));

            if (isTestCol == null) return;

            var row = dgvModulos.Rows[e.RowIndex];

            bool isTest = false;
            var v = row.Cells[isTestCol.Index].Value;
            if (v != null && v != DBNull.Value)
                bool.TryParse(v.ToString(), out isTest);

            if (isTest)
            {
                // ✅ ámbar suave
                row.DefaultCellStyle.BackColor = Color.FromArgb(255, 245, 200);
                row.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 230, 160);
                row.DefaultCellStyle.ForeColor = Color.Black;
                row.DefaultCellStyle.SelectionForeColor = Color.Black;
            }
            else
            {
                // ✅ reset (evita “arrastre” de estilos)
                row.DefaultCellStyle.BackColor = dgvModulos.DefaultCellStyle.BackColor;
                row.DefaultCellStyle.SelectionBackColor = dgvModulos.DefaultCellStyle.SelectionBackColor;
                row.DefaultCellStyle.ForeColor = dgvModulos.DefaultCellStyle.ForeColor;
                row.DefaultCellStyle.SelectionForeColor = dgvModulos.DefaultCellStyle.SelectionForeColor;
            }
        }


        private void AjustarAnchosModulosAdmin()
        {
            if (dgvModulos == null || !dgvModulos.IsHandleCreated) return;
            
            try
            {
                dgvModulos.SuspendLayout();

                if (dgvModulos.Columns["Name"] != null)
                {
                    dgvModulos.Columns["Name"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    dgvModulos.Columns["Name"].MinimumWidth = 150;
                }

                if (dgvModulos.Columns["Category"] != null)
                {
                    dgvModulos.Columns["Category"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                    dgvModulos.Columns["Category"].Width = 110;
                }

                if (dgvModulos.Columns["RolesMinTypeAut"] != null)
                {
                    dgvModulos.Columns["RolesMinTypeAut"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                    dgvModulos.Columns["RolesMinTypeAut"].Width = 100;
                }

                if (dgvModulos.Columns["Plant"] != null)
                {
                    dgvModulos.Columns["Plant"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                    dgvModulos.Columns["Plant"].Width = 100;
                }

                dgvModulos.ResumeLayout();
            }


            catch (Exception ex)
            {
                Debug.WriteLine($"Error ajustando anchos: {ex.Message}");
            }
        }

        // private void ConfigureUsersGrid()
        // {
        //     if (dgvUsuarios == null || dgvUsuarios.Columns.Count == 0)
        //     {
        //         Debug.WriteLine("⚠️ ConfigureUsersGrid: Grid vacío");
        //         return;
        //     }

        //     try
        //     {
        //         dgvUsuarios.SuspendLayout();

        //         dgvUsuarios.ReadOnly = false;
        //         dgvUsuarios.AllowUserToAddRows = false;
        //         dgvUsuarios.AllowUserToDeleteRows = false;
        //         dgvUsuarios.EditMode = DataGridViewEditMode.EditOnEnter;
        //         dgvUsuarios.SelectionMode = DataGridViewSelectionMode.CellSelect;


        //         if (dgvUsuarios.Columns["USU_EmpID"] != null)
        //         {
        //             dgvUsuarios.Columns["USU_EmpID"].Visible = false;   // ✅ ocultar
        //             dgvUsuarios.Columns["USU_EmpID"].ReadOnly = true;   // conserva dato para guardado/lógica
        //         }


        //         if (dgvUsuarios.Columns["USU_UserLog"] != null)
        //         {
        //             dgvUsuarios.Columns["USU_UserLog"].HeaderText = "Usuario";
        //             dgvUsuarios.Columns["USU_UserLog"].ReadOnly = true;
        //         }

           

        //         if (dgvUsuarios.Columns["USU_TypeAut"] != null)
        //         {
        //             int roleIndex = dgvUsuarios.Columns["USU_TypeAut"].Index;
        //             dgvUsuarios.Columns.RemoveAt(roleIndex);

        //             var roleCombo = new DataGridViewComboBoxColumn
        //             {
        //                 Name = "USU_TypeAut",
        //                 HeaderText = "Rol",
        //                 DataPropertyName = "USU_TypeAut",
        //                 DataSource = new[]
        //                 {
        //             new { Value = 1, Display = "Viewer" },
        //             new { Value = 2, Display = "Operator" },
        //             new { Value = 3, Display = "Supervisor" },
        //             new { Value = 4, Display = "AdminDept" },
        //             new { Value = 5, Display = "SysAdmin" }
        //         },
        //                 ValueMember = "Value",
        //                 DisplayMember = "Display",
        //                 ReadOnly = false,
        //                 DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox
        //             };

        //             dgvUsuarios.Columns.Insert(roleIndex, roleCombo);
        //             Debug.WriteLine("ComboBox TypeAut creado");
        //         }

        //         if (dgvUsuarios.Columns["USU_Status"] != null)
        //         {
        //             int statusIndex = dgvUsuarios.Columns["USU_Status"].Index;
        //             dgvUsuarios.Columns.RemoveAt(statusIndex);

        //             var statusCombo = new DataGridViewComboBoxColumn
        //             {
        //                 Name = "USU_Status",
        //                 HeaderText = "Estado",
        //                 DataPropertyName = "USU_Status",   // sigue enlazado al campo 0/1
        //                 DataSource = new[]
        //                  {
        //                     new { Value = 0, Display = "Inactivo" },
        //                     new { Value = 1, Display = "Activo" }
        //                 },
        //                 ValueMember = "Value",             // lo que se guarda en el DataTable (0/1)
        //                 DisplayMember = "Display",         // lo que se muestra en la celda ("Activo"/"Inactivo")
        //                 ReadOnly = false,
        //                 DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox
        //             };

        //             dgvUsuarios.Columns.Insert(statusIndex, statusCombo);

        //             Debug.WriteLine("ComboBox Status creado");
        //         }

        //         if (dgvUsuarios.Columns["USU_UserPLant"] != null)
        //         {
        //             int plantIndex = dgvUsuarios.Columns["USU_UserPLant"].Index;
        //             dgvUsuarios.Columns.RemoveAt(plantIndex);

        //             var plantCombo = new DataGridViewComboBoxColumn
        //             {
        //                 Name = "USU_UserPLant",
        //                 HeaderText = "Planta",
        //                 DataPropertyName = "USU_UserPLant",
        //                 DataSource = new[]
        //                 {
        //             new { Value = 1, Display = "MTY" },
        //             new { Value = 2, Display = "QRO" },
        //             new { Value = 3, Display = "TIJ" }
        //         },
        //                 ValueMember = "Value",
        //                 DisplayMember = "Display",
        //                 ReadOnly = false,
        //                 DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox
        //             };

        //             dgvUsuarios.Columns.Insert(plantIndex, plantCombo);
        //             Debug.WriteLine("✅ ComboBox UserPLant creado");
        //         }

               

        //         //  MTY_Access
        //         if (dgvUsuarios.Columns.Contains("MTY_Access") && dgvUsuarios.Columns["MTY_Access"] != null)
        //         {
        //             int mtyIndex = dgvUsuarios.Columns["MTY_Access"].Index;
        //             dgvUsuarios.Columns.RemoveAt(mtyIndex);

        //             var mtyCheckbox = new DataGridViewCheckBoxColumn
        //             {
        //                 Name = "MTY_Access",
        //                 HeaderText = "✓ MTY",
        //                 DataPropertyName = "MTY_Access",
        //                 TrueValue = true,
        //                 FalseValue = false,
        //                 ReadOnly = false,
        //                 Width = 60
        //             };

        //             dgvUsuarios.Columns.Insert(mtyIndex, mtyCheckbox);
        //             Debug.WriteLine(" Checkbox MTY_Access creado");
        //         }
        //         else
        //         {
        //             var mtyCheckbox = new DataGridViewCheckBoxColumn
        //             {
        //                 Name = "MTY_Access",
        //                 HeaderText = " MTY",
        //                 DataPropertyName = "MTY_Access",
        //                 TrueValue = true,
        //                 FalseValue = false,
        //                 ReadOnly = false,
        //                 Width = 60
        //             };

        //             dgvUsuarios.Columns.Add(mtyCheckbox);
        //             Debug.WriteLine(" Checkbox MTY_Access NO existía, se agregó al final");
        //         }

        //         // ✅ QRO_Access
        //         if (dgvUsuarios.Columns.Contains("QRO_Access") && dgvUsuarios.Columns["QRO_Access"] != null)
        //         {
        //             int qroIndex = dgvUsuarios.Columns["QRO_Access"].Index;
        //             dgvUsuarios.Columns.RemoveAt(qroIndex);

        //             var qroCheckbox = new DataGridViewCheckBoxColumn
        //             {
        //                 Name = "QRO_Access",
        //                 HeaderText = " QRO",
        //                 DataPropertyName = "QRO_Access",
        //                 TrueValue = true,
        //                 FalseValue = false,
        //                 ReadOnly = false,
        //                 Width = 60
        //             };

        //             dgvUsuarios.Columns.Insert(qroIndex, qroCheckbox);
        //             Debug.WriteLine("Checkbox QRO_Access creado");
        //         }
        //         else
        //         {
        //             var qroCheckbox = new DataGridViewCheckBoxColumn
        //             {
        //                 Name = "QRO_Access",
        //                 HeaderText = " QRO",
        //                 DataPropertyName = "QRO_Access",
        //                 TrueValue = true,
        //                 FalseValue = false,
        //                 ReadOnly = false,
        //                 Width = 60
        //             };

        //             dgvUsuarios.Columns.Add(qroCheckbox);
        //             Debug.WriteLine(" Checkbox QRO_Access NO existía, se agregó al final");
        //         }

        //         //  TIJ_Access
        //         if (dgvUsuarios.Columns.Contains("TIJ_Access") && dgvUsuarios.Columns["TIJ_Access"] != null)
        //         {
        //             int tijIndex = dgvUsuarios.Columns["TIJ_Access"].Index;
        //             dgvUsuarios.Columns.RemoveAt(tijIndex);

        //             var tijCheckbox = new DataGridViewCheckBoxColumn
        //             {
        //                 Name = "TIJ_Access",
        //                 HeaderText = " TIJ",
        //                 DataPropertyName = "TIJ_Access",
        //                 TrueValue = true,
        //                 FalseValue = false,
        //                 ReadOnly = false,
        //                 Width = 60
        //             };

        //             dgvUsuarios.Columns.Insert(tijIndex, tijCheckbox);
        //             Debug.WriteLine(" Checkbox TIJ_Access creado");
        //         }
        //         else
        //         {
        //             var tijCheckbox = new DataGridViewCheckBoxColumn
        //             {
        //                 Name = "TIJ_Access",
        //                 HeaderText = " TIJ",
        //                 DataPropertyName = "TIJ_Access",
        //                 TrueValue = true,
        //                 FalseValue = false,
        //                 ReadOnly = false,
        //                 Width = 60
        //             };

        //             dgvUsuarios.Columns.Add(tijCheckbox);
        //             Debug.WriteLine(" Checkbox TIJ_Access NO existía, se agregó al final");
        //         }

        //         dgvUsuarios.ResumeLayout();


        //         if (dgvUsuarios.IsHandleCreated && dgvUsuarios.Visible)
        //         {
        //             AjustarAnchosUsuarios();
        //         }
        //         else
        //         {
        //             EventHandler handlerCreated = null;
        //             EventHandler handlerVisible = null;

        //             handlerCreated = (s, e) =>
        //             {
        //                 dgvUsuarios.HandleCreated -= handlerCreated;
        //                 dgvUsuarios.BeginInvoke(new Action(AjustarAnchosUsuarios));
        //             };

        //             handlerVisible = (s, e) =>
        //             {
        //                 if (dgvUsuarios.Visible)
        //                 {
        //                     dgvUsuarios.VisibleChanged -= handlerVisible;
        //                     dgvUsuarios.BeginInvoke(new Action(AjustarAnchosUsuarios));
        //                 }
        //             };

        //             dgvUsuarios.HandleCreated += handlerCreated;
        //             dgvUsuarios.VisibleChanged += handlerVisible;
        //         }

        //         Debug.WriteLine(" ConfigureUsersGrid completado exitosamente");
        //     }
        //     catch (Exception ex)
        //     {
        //         Debug.WriteLine($" ERROR en ConfigureUsersGrid: {ex.Message}");
        //         Debug.WriteLine($"   StackTrace: {ex.StackTrace}");
        //         MessageBox.Show($"Error configurando grid: {ex.Message}\n\n{ex.StackTrace}",
        //             "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //     }
        // }

private void ConfigureUsersGrid()
        {
            if (dgvUsuarios == null || dgvUsuarios.Columns.Count == 0)
            {
                Debug.WriteLine("⚠️ ConfigureUsersGrid: Grid vacío");
                return;
            }

            try
            {
                dgvUsuarios.SuspendLayout();

                dgvUsuarios.ReadOnly = false;
                dgvUsuarios.AllowUserToAddRows = false;
                dgvUsuarios.AllowUserToDeleteRows = false;
                dgvUsuarios.EditMode = DataGridViewEditMode.EditOnEnter;
                dgvUsuarios.SelectionMode = DataGridViewSelectionMode.CellSelect;


                if (dgvUsuarios.Columns["USU_EmpID"] != null)
                {
                    dgvUsuarios.Columns["USU_EmpID"].Visible = false;   // ✅ ocultar
                    dgvUsuarios.Columns["USU_EmpID"].ReadOnly = true;   // conserva dato para guardado/lógica
                }


                if (dgvUsuarios.Columns["USU_UserLog"] != null)
                {
                    dgvUsuarios.Columns["USU_UserLog"].HeaderText = "Usuario";
                    dgvUsuarios.Columns["USU_UserLog"].ReadOnly = true;
                }

           

                if (dgvUsuarios.Columns["USU_TypeAut"] != null)
                {
                    int roleIndex = dgvUsuarios.Columns["USU_TypeAut"].Index;
                    dgvUsuarios.Columns.RemoveAt(roleIndex);

                    var roleCombo = new DataGridViewComboBoxColumn
                    {
                        Name = "USU_TypeAut",
                        HeaderText = "Rol",
                        DataPropertyName = "USU_TypeAut",
                        DataSource = new[]
                        {
                    new { Value = 1, Display = "Viewer" },
                    new { Value = 2, Display = "Operator" },
                    new { Value = 3, Display = "Supervisor" },
                    new { Value = 4, Display = "AdminDept" },
                    new { Value = 5, Display = "SysAdmin" }
                },
                        ValueMember = "Value",
                        DisplayMember = "Display",
                        ReadOnly = false,
                        DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox
                    };

                    dgvUsuarios.Columns.Insert(roleIndex, roleCombo);
                    Debug.WriteLine("ComboBox TypeAut creado");
                }

                if (dgvUsuarios.Columns["USU_Status"] != null)
                {
                    int statusIndex = dgvUsuarios.Columns["USU_Status"].Index;
                    dgvUsuarios.Columns.RemoveAt(statusIndex);

                    var statusCombo = new DataGridViewComboBoxColumn
                    {
                        Name = "USU_Status",
                        HeaderText = "Estado",
                        DataPropertyName = "USU_Status",   // sigue enlazado al campo 0/1
                        DataSource = new[]
                         {
                            new { Value = 0, Display = "Inactivo" },
                            new { Value = 1, Display = "Activo" }
                        },
                        ValueMember = "Value",             // lo que se guarda en el DataTable (0/1)
                        DisplayMember = "Display",         // lo que se muestra en la celda ("Activo"/"Inactivo")
                        ReadOnly = false,
                        DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox
                    };

                    dgvUsuarios.Columns.Insert(statusIndex, statusCombo);

                    Debug.WriteLine("ComboBox Status creado");
                }

                if (dgvUsuarios.Columns["USU_UserPLant"] != null)
                {
                    int plantIndex = dgvUsuarios.Columns["USU_UserPLant"].Index;
                    dgvUsuarios.Columns.RemoveAt(plantIndex);

                    var plantCombo = new DataGridViewComboBoxColumn
                    {
                        Name = "USU_UserPLant",
                        HeaderText = "Planta",
                        DataPropertyName = "USU_UserPLant",
                        DataSource = new[]
                        {
                    new { Value = 1, Display = "MTY" },
                    new { Value = 2, Display = "QRO" },
                    new { Value = 3, Display = "TIJ" }
                },
                        ValueMember = "Value",
                        DisplayMember = "Display",
                        ReadOnly = false,
                        DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox
                    };

                    dgvUsuarios.Columns.Insert(plantIndex, plantCombo);
                    Debug.WriteLine("✅ ComboBox UserPLant creado");
                }

               

                //  MTY_Access
                if (dgvUsuarios.Columns.Contains("MTY_Access") && dgvUsuarios.Columns["MTY_Access"] != null)
                {
                    int mtyIndex = dgvUsuarios.Columns["MTY_Access"].Index;
                    dgvUsuarios.Columns.RemoveAt(mtyIndex);

                    var mtyCheckbox = new DataGridViewCheckBoxColumn
                    {
                        Name = "MTY_Access",
                        HeaderText = "✓ MTY",
                        DataPropertyName = "MTY_Access",
                        TrueValue = true,
                        FalseValue = false,
                        ReadOnly = false,
                        Width = 60
                    };

                    dgvUsuarios.Columns.Insert(mtyIndex, mtyCheckbox);
                    Debug.WriteLine(" Checkbox MTY_Access creado");
                }
                else
                {
                    var mtyCheckbox = new DataGridViewCheckBoxColumn
                    {
                        Name = "MTY_Access",
                        HeaderText = " MTY",
                        DataPropertyName = "MTY_Access",
                        TrueValue = true,
                        FalseValue = false,
                        ReadOnly = false,
                        Width = 60
                    };

                    dgvUsuarios.Columns.Add(mtyCheckbox);
                    Debug.WriteLine(" Checkbox MTY_Access NO existía, se agregó al final");
                }

                // ✅ QRO_Access
                if (dgvUsuarios.Columns.Contains("QRO_Access") && dgvUsuarios.Columns["QRO_Access"] != null)
                {
                    int qroIndex = dgvUsuarios.Columns["QRO_Access"].Index;
                    dgvUsuarios.Columns.RemoveAt(qroIndex);

                    var qroCheckbox = new DataGridViewCheckBoxColumn
                    {
                        Name = "QRO_Access",
                        HeaderText = " QRO",
                        DataPropertyName = "QRO_Access",
                        TrueValue = true,
                        FalseValue = false,
                        ReadOnly = false,
                        Width = 60
                    };

                    dgvUsuarios.Columns.Insert(qroIndex, qroCheckbox);
                    Debug.WriteLine("Checkbox QRO_Access creado");
                }
                else
                {
                    var qroCheckbox = new DataGridViewCheckBoxColumn
                    {
                        Name = "QRO_Access",
                        HeaderText = " QRO",
                        DataPropertyName = "QRO_Access",
                        TrueValue = true,
                        FalseValue = false,
                        ReadOnly = false,
                        Width = 60
                    };

                    dgvUsuarios.Columns.Add(qroCheckbox);
                    Debug.WriteLine(" Checkbox QRO_Access NO existía, se agregó al final");
                }

                //  TIJ_Access
                if (dgvUsuarios.Columns.Contains("TIJ_Access") && dgvUsuarios.Columns["TIJ_Access"] != null)
                {
                    int tijIndex = dgvUsuarios.Columns["TIJ_Access"].Index;
                    dgvUsuarios.Columns.RemoveAt(tijIndex);

                    var tijCheckbox = new DataGridViewCheckBoxColumn
                    {
                        Name = "TIJ_Access",
                        HeaderText = " TIJ",
                        DataPropertyName = "TIJ_Access",
                        TrueValue = true,
                        FalseValue = false,
                        ReadOnly = false,
                        Width = 60
                    };

                    dgvUsuarios.Columns.Insert(tijIndex, tijCheckbox);
                    Debug.WriteLine(" Checkbox TIJ_Access creado");
                }
                else
                {
                    var tijCheckbox = new DataGridViewCheckBoxColumn
                    {
                        Name = "TIJ_Access",
                        HeaderText = " TIJ",
                        DataPropertyName = "TIJ_Access",
                        TrueValue = true,
                        FalseValue = false,
                        ReadOnly = false,
                        Width = 60
                    };

                    dgvUsuarios.Columns.Add(tijCheckbox);
                    Debug.WriteLine(" Checkbox TIJ_Access NO existía, se agregó al final");
                }

                dgvUsuarios.ResumeLayout();


                if (dgvUsuarios.IsHandleCreated && dgvUsuarios.Visible)
                {
                    AjustarAnchosUsuarios();
                }
                else
                {
                    EventHandler handlerCreated = null;
                    EventHandler handlerVisible = null;

                    handlerCreated = (s, e) =>
                    {
                        dgvUsuarios.HandleCreated -= handlerCreated;
                        dgvUsuarios.BeginInvoke(new Action(AjustarAnchosUsuarios));
                    };

                    handlerVisible = (s, e) =>
                    {
                        if (dgvUsuarios.Visible)
                        {
                            dgvUsuarios.VisibleChanged -= handlerVisible;
                            dgvUsuarios.BeginInvoke(new Action(AjustarAnchosUsuarios));
                        }
                    };

                    dgvUsuarios.HandleCreated += handlerCreated;
                    dgvUsuarios.VisibleChanged += handlerVisible;
                }

                Debug.WriteLine(" ConfigureUsersGrid completado exitosamente");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($" ERROR en ConfigureUsersGrid: {ex.Message}");
                Debug.WriteLine($"   StackTrace: {ex.StackTrace}");
                MessageBox.Show($"Error configurando grid: {ex.Message}\n\n{ex.StackTrace}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void AjustarAnchosUsuarios()
        {
            if (dgvUsuarios == null || !dgvUsuarios.IsHandleCreated) return;

            try
            {
                dgvUsuarios.SuspendLayout();

                //if (dgvUsuarios.Columns["USU_EmpID"] != null)
                //{
                //    dgvUsuarios.Columns["USU_EmpID"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                //    dgvUsuarios.Columns["USU_EmpID"].Width = 100;
                //}

                if (dgvUsuarios.Columns["USU_UserLog"] != null)
                {
                    dgvUsuarios.Columns["USU_UserLog"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    dgvUsuarios.Columns["USU_UserLog"].MinimumWidth = 120;
                }

                if (dgvUsuarios.Columns["USU_TypeAut"] != null)
                {
                    dgvUsuarios.Columns["USU_TypeAut"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                    dgvUsuarios.Columns["USU_TypeAut"].Width = 120;
                }

                if (dgvUsuarios.Columns["USU_Status"] != null)
                {
                    dgvUsuarios.Columns["USU_Status"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                    dgvUsuarios.Columns["USU_Status"].Width = 80;
                }

                if (dgvUsuarios.Columns["USU_UserPLant"] != null)
                {
                    dgvUsuarios.Columns["USU_UserPLant"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                    dgvUsuarios.Columns["USU_UserPLant"].Width = 120;
                }

                if (dgvUsuarios.Columns["MTY_Access"] != null)
                {
                    dgvUsuarios.Columns["MTY_Access"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                    dgvUsuarios.Columns["MTY_Access"].Width = 60;
                }

                if (dgvUsuarios.Columns["QRO_Access"] != null)
                {
                    dgvUsuarios.Columns["QRO_Access"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                    dgvUsuarios.Columns["QRO_Access"].Width = 60;
                }

                if (dgvUsuarios.Columns["TIJ_Access"] != null)
                {
                    dgvUsuarios.Columns["TIJ_Access"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                    dgvUsuarios.Columns["TIJ_Access"].Width = 60;
                }

                dgvUsuarios.ResumeLayout();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error ajustando anchos de columnas usuarios: {ex.Message}");
            }
        }




       
        private void LoadPlantFilter()
        {
            if (cboPlantFilter == null) return;

            cboPlantFilter.Items.Clear();
            cboPlantFilter.Items.Add(new { Value = 0, Text = "Todas las plantas" });
            cboPlantFilter.Items.Add(new { Value = 1, Text = "MTY" });
            cboPlantFilter.Items.Add(new { Value = 2, Text = "QRO" });
            cboPlantFilter.Items.Add(new { Value = 3, Text = "TIJ" });

            cboPlantFilter.DisplayMember = "Text";
            cboPlantFilter.ValueMember = "Value";
            cboPlantFilter.SelectedIndex = 0;
            cboPlantFilter.Enabled = false;
            ////////////////////////////////////////////////////////////////////////////////
            if (cboPlantP == null) return;

            cboPlantP.Items.Clear();
            cboPlantP.Items.Add(new { Value = 0, Text = "Todas las plantas" });
            cboPlantP.Items.Add(new { Value = 1, Text = "MTY" });
            cboPlantP.Items.Add(new { Value = 2, Text = "QRO" });
            cboPlantP.Items.Add(new { Value = 3, Text = "TIJ" });

            cboPlantP.DisplayMember = "Text";
            cboPlantP.ValueMember = "Value";
            cboPlantP.SelectedIndex = 0;
            cboPlantP.Enabled = chkPlantP.Checked;

            ConfigureModulesAdminGrid();
            LoadModules();
        }


        private void chkFiltrarPorPlanta_CheckedChanged(object sender, EventArgs e)
        {
            cboPlantP.Enabled = chkPlantP.Checked;
            LoadModules(); // recargar con el nuevo filtro
        }



        //void FilterUsersByPlant()
        //{
        //    AdminController.FilterUsersByPlant();
        //}



        private void BtnAdminGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                string currentModuleButtonName = null;
                if (dgvModulos?.CurrentRow?.DataBoundItem is DataRowView drv)
                {
                    currentModuleButtonName = Convert.ToString(drv["ButtonName"]);
                }

                _mainController.SaveAdminChanges(currentModuleButtonName);

                if (btnAdminGuardar != null)
                {
                    btnAdminGuardar.Enabled = false;
                    btnAdminGuardar.BackColor = SystemColors.Control;
                }

                UpdateStatus("Cambios guardados exitosamente");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvModulos_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvModulos?.CurrentRow?.DataBoundItem is DataRowView drv)
            {
                string buttonName = Convert.ToString(drv["ButtonName"]);
                BuildOverridesViewFor(buttonName);
            }
        }

        private void DgvModulos_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (Session.TypeAut < 4 || e.RowIndex < 0) return;

            var col = dgvModulos.Columns[e.ColumnIndex].DataPropertyName;

            if (col == "RolesMinTypeAut")
            {
                if (int.TryParse(Convert.ToString(e.Value), out int r))
                {
                    e.Value = _roleManager.GetRoleName(r);
                    e.FormattingApplied = true;
                }
            }

            if (dgvModulos.Columns[e.ColumnIndex].Name == "Plant" && e.Value != null)
            {
                switch (e.Value.ToString())
                {
                    case "1":
                        e.Value = "MTY";
                        e.CellStyle.BackColor = Color.FromArgb(230, 245, 255);
                        e.CellStyle.ForeColor = Color.FromArgb(0, 102, 204);
                        break;
                    case "2":
                        e.Value = "QRO";
                        e.CellStyle.BackColor = Color.FromArgb(255, 240, 230);
                        e.CellStyle.ForeColor = Color.FromArgb(204, 102, 0);
                        break;
                    case "3":
                        e.Value = "TIJ";
                        e.CellStyle.BackColor = Color.FromArgb(240, 255, 230);
                        e.CellStyle.ForeColor = Color.FromArgb(51, 153, 51);
                        break;
                    default:
                        e.Value = "???";
                        e.CellStyle.BackColor = Color.FromArgb(240, 240, 240);
                        e.CellStyle.ForeColor = Color.Gray;
                        break;
                }

                e.FormattingApplied = true; // evita que se sobreescriba
            }


        }

        private void DgvUsuarios_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (!_adminCanEdit || _dtUsers == null) return;

            try
            {
                UpdateStatus(" Usuario modificado - Presione GUARDAR para aplicar cambios");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al actualizar usuario: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        #region Overrides Management
        private void LoadOverrides()
        {
            _mainController.LoadOverrides();
        }

        private void BuildOverridesViewFor(string buttonName)
        {
            if (_dtUsers == null || dgvOverrides == null) return;

            try
            {
                _dtOverridesView = new DataTable();
                _dtOverridesView.Columns.Add("EmpId", typeof(string));
                _dtOverridesView.Columns.Add("UserName", typeof(string));
                _dtOverridesView.Columns.Add("RoleName", typeof(string));
                _dtOverridesView.Columns.Add("Override", typeof(int));

                foreach (DataRow userRow in EnumerateVisibleUsersForOverrides())
                {
                    string empId = Convert.ToString(userRow["USU_EmpID"]);
                    string userName = Convert.ToString(userRow["USU_UserLog"]);
                    int userRole = Convert.ToInt32(userRow["USU_TypeAut"]);

                    var ov = _overrides.Get(buttonName, empId) ?? 0;
                    _dtOverridesView.Rows.Add(empId, userName, _roleManager.GetRoleName(userRole), ov);
                }


                var bsOverrides = new BindingSource { DataSource = _dtOverridesView };
                dgvOverrides.DataSource = bsOverrides;

               

                if (dgvOverrides.IsHandleCreated)
                {
                    dgvOverrides.BeginInvoke(new Action(ConfigureOverridesColumns));
                }
                else
                {
                    dgvOverrides.HandleCreated += (s, e) =>
                        dgvOverrides.BeginInvoke(new Action(ConfigureOverridesColumns));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al construir vista de overrides: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private IEnumerable<DataRow> EnumerateVisibleUsersForOverrides()
        {
            if (dgvUsuarios?.DataSource is BindingSource bs)
            {
                // Lo normal con el cambio: bs.DataSource = _dtUsers.DefaultView
                if (bs.List is DataView dvList)
                    return dvList.Cast<DataRowView>().Select(x => x.Row);

                if (bs.DataSource is DataView dvSrc)
                    return dvSrc.Cast<DataRowView>().Select(x => x.Row);

                if (bs.DataSource is DataTable dtSrc)
                    return dtSrc.AsEnumerable();
            }

            if (dgvUsuarios?.DataSource is DataView dv)
                return dv.Cast<DataRowView>().Select(x => x.Row);

            if (dgvUsuarios?.DataSource is DataTable dt)
                return dt.AsEnumerable();

            // fallback
            return _dtUsers?.AsEnumerable() ?? Enumerable.Empty<DataRow>();
        }


        private void ConfigureOverridesColumns()
        {
            if (dgvOverrides == null || !dgvOverrides.IsHandleCreated || dgvOverrides.Columns.Count == 0)
                return;

            try
            {
                dgvOverrides.SuspendLayout();

                var empIdCol = dgvOverrides.Columns["EmpId"];
                if (empIdCol != null)
                {
                    empIdCol.Visible = false;  // ✅ ocultar columna ID
                    empIdCol.ReadOnly = true;  // conserva dato interno
                }


                var userNameCol = dgvOverrides.Columns["UserName"];
                if (userNameCol != null)
                {
                    userNameCol.HeaderText = "Usuario";
                    userNameCol.ReadOnly = true;
                    userNameCol.Width = 180;  // antes 140
                }


                var roleNameCol = dgvOverrides.Columns["RoleName"];
                if (roleNameCol != null)
                {
                    roleNameCol.HeaderText = "Rol Base";
                    roleNameCol.ReadOnly = true;
                    roleNameCol.Width = 100;
                }

                var overrideCol = dgvOverrides.Columns["Override"];
                if (overrideCol != null)
                {
                    int overrideIndex = overrideCol.Index;
                    dgvOverrides.Columns.Remove(overrideCol);

                    var comboCol = new DataGridViewComboBoxColumn
                    {
                        Name = "Override",
                        HeaderText = "Permiso",
                        DataPropertyName = "Override",
                        DataSource = new[]
                        {
                    new { Value = -1, Display = " Denegar" },
                    new { Value = 0, Display = " Heredado" },
                    new { Value = 1, Display = " Permitir" }
                },
                        ValueMember = "Value",
                        DisplayMember = "Display",
                        Width = 130,
                        ReadOnly = false, 
                        DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox, 
                        FlatStyle = FlatStyle.Flat
                    };

                    dgvOverrides.Columns.Insert(overrideIndex, comboCol);
                }

                dgvOverrides.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
                dgvOverrides.AllowUserToAddRows = false;
                dgvOverrides.AllowUserToDeleteRows = false;
                dgvOverrides.SelectionMode = DataGridViewSelectionMode.CellSelect;
                dgvOverrides.MultiSelect = false;
                dgvOverrides.RowHeadersVisible = false;
                dgvOverrides.ReadOnly = false; 
                dgvOverrides.EditMode = DataGridViewEditMode.EditOnEnter;

                dgvOverrides.ResumeLayout();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error configurando columnas de overrides: {ex.Message}");
            }
        }

        private void DgvOverrides_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvOverrides.IsCurrentCellDirty)
            {
                dgvOverrides.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void DgvOverrides_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvModulos?.CurrentRow == null) return;

            var drv = dgvModulos.CurrentRow.DataBoundItem as DataRowView;
            if (drv == null) return;

            string buttonName = Convert.ToString(drv["ButtonName"]);
            ApplyOneOverrideFromRow(buttonName, e.RowIndex);

            UpdateStatus(" Override modificado - Presione GUARDAR para aplicar cambios");

            if (btnAdminGuardar != null && _adminCanEdit)
            {
                btnAdminGuardar.Enabled = true;
                btnAdminGuardar.BackColor = Color.FromArgb(255, 235, 180); 
            }
        }

        private void ApplyOneOverrideFromRow(string buttonName, int rowIndex)
        {
            if (_dtOverridesView == null || rowIndex >= _dtOverridesView.Rows.Count) return;

            var row = _dtOverridesView.Rows[rowIndex];
            string empId = Convert.ToString(row["EmpId"]);
            int overrideValue = Convert.ToInt32(row["Override"]);

            _overrides.Set(buttonName, empId, overrideValue);
        }

        private void SaveAllOverrides()
        {
            if (!_adminCanEdit || dgvModulos?.CurrentRow == null) return;

            var drv = dgvModulos.CurrentRow.DataBoundItem as DataRowView;
            if (drv == null) return;

            string buttonName = Convert.ToString(drv["ButtonName"]);

            if (_dtOverridesView != null)
            {
                _dataAccess.ReplaceOverrides(buttonName, _dtOverridesView);
            }
        }

        private void DgvOverrides_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            try
            {
                var row = dgvOverrides.Rows[e.RowIndex];
                var cellValue = row.Cells["Override"].Value;

                if (cellValue == null || cellValue == DBNull.Value) return;

                int overrideValue = Convert.ToInt32(cellValue);

                switch (overrideValue)
                {
                    case 1:
                        row.DefaultCellStyle.BackColor = Color.FromArgb(230, 255, 230);
                        row.DefaultCellStyle.ForeColor = Color.DarkGreen;
                        break;
                    case -1:
                        row.DefaultCellStyle.BackColor = Color.FromArgb(255, 230, 230);
                        row.DefaultCellStyle.ForeColor = Color.DarkRed;
                        break;
                    default:
                        row.DefaultCellStyle.BackColor = Color.White;
                        row.DefaultCellStyle.ForeColor = Color.Black;
                        break;
                }
            }
            catch { }
        }
        #endregion

        #region Context Menu
        private void OpenContextSelected(bool asAdmin)
        {
            if (cmuModulo?.SourceControl is Control ctrl && ctrl.Tag is ModuleDef m)
            {
                _moduleService.LaunchModule(ctrl.Name, m, asAdmin, ALLOWED_ROOTS, UpdateStatus);
            }
        }

        private void CopyModulePathFromContext()
        {
            if (cmuModulo?.SourceControl is Control ctrl && ctrl.Tag is ModuleDef m && !string.IsNullOrEmpty(m.ExePath))
            {
                Clipboard.SetText(m.ExePath);
                UpdateStatus("Ruta copiada al portapapeles");
            }
        }

        private void ShowModulePropertiesFromContext()
        {
            if (cmuModulo?.SourceControl is Control ctrl && ctrl.Tag is ModuleDef m)
            {
                var info = $"Nombre: {m.Name}\n" +
                          $"Ruta: {m.ExePath ?? "(no especificada)"}\n" +
                          $"Directorio: {m.WorkingDir ?? "(no especificado)"}\n" +
                          $"Icono: {m.IconPath ?? "(usar icono del ejecutable)"}\n" +
                          $"Categoría: {m.Category}\n" +
                          $"Rol mínimo: {_roleManager.GetRoleName(m.RolesMinTypeAut)}\n" +
                          $"Requiere elevación: {(m.RequiresElevation ? "Sí" : "No")}";

                MessageBox.Show(info, "Propiedades del Módulo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        #endregion

        #region UI Helpers
        private void UpdateStatusBar()
        {
            if (tsslUser != null)
                tsslUser.Text = $"Usuario: {Session.LogonName ?? "—"}";
            if (tsslRole != null)
                tsslRole.Text = $"Rol: {_roleManager.GetRoleName(Session.TypeAut)}";
            if (tsslPlant != null)
            {
                string plantName = Session.Sucursal == 1 ? "MTY" :
                                  Session.Sucursal == 2 ? "QRO" :
                                  Session.Sucursal == 3 ? "TIJ" : "—";
                tsslPlant.Text = $"Planta: {plantName}";
            }
            if (tsslEstado != null)
                tsslEstado.Text = "Listo";
        }

        private void UpdateStatus(string message)
        {
            if (tsslEstado != null)
            {
                tsslEstado.Text = message;
                Application.DoEvents();
            }
        }

        private void LoadFavorites()
        {
            _mainController.LoadFavorites();
        }

        private void SwitchByCategory(string node)
        {
            if (string.IsNullOrEmpty(node)) return;

            switch (node)
            {
                case "Dashboard":
                   // if (tabDashboard != null) tabMain.SelectedTab = tabDashboard;
                    break;
                case "Módulos GPI":  
                case "Operación":     
                case "Consultas":     
                    if (tabModulos?.Visible == true) tabMain.SelectedTab = tabModulos;
                    break;
                case "Administración":
                    if (tabAdmin != null && tabMain.TabPages.Contains(tabAdmin))
                        tabMain.SelectedTab = tabAdmin;
                    break;

                case "Configuración":
                    if (tabConfig != null && tabMain.TabPages.Contains(tabConfig))
                        tabMain.SelectedTab = tabConfig;
                    break;

            }
        }

        private void ApplySearch(string text, FlowLayoutPanel scope)
        {
            _mainController.SearchModules(text);
            // La implementación real de búsqueda debe estar aquí en MainForm
            // ya que tiene acceso directo a los controles

            if (scope == null || string.IsNullOrWhiteSpace(text))
            {
                // Mostrar todos
                foreach (Control ctrl in scope?.Controls ?? Enumerable.Empty<Control>())
                {
                    if (ctrl.Tag is ModuleDef m)
                    {
                        bool canSee = _roleManager.CanSeeModule(
                            ctrl.Name, m, Session.TypeAut,
                            Session.EmpId ?? Session.LogonName, _overrides);
                        ctrl.Visible = canSee;
                    }
                }
                return;
            }

            // Filtrar por texto
            foreach (Control ctrl in scope.Controls)
            {
                if (ctrl.Tag is ModuleDef module)
                {
                    bool nameMatch = module.Name.IndexOf(text,
                        StringComparison.OrdinalIgnoreCase) >= 0;
                    bool canSee = _roleManager.CanSeeModule(
                        ctrl.Name, module, Session.TypeAut,
                        Session.EmpId ?? Session.LogonName, _overrides);

                    ctrl.Visible = nameMatch && canSee;
                }
            }
        }



        private bool _isRefreshingAll = false;

        private void RefreshAll()
        {
            if (_isRefreshingAll) return;
            _isRefreshingAll = true;

            string desiredTabName = tabMain?.SelectedTab?.Name;
            int desiredTabIndex = tabMain?.SelectedIndex ?? -1;

            if (tabMain != null)
            {
                tabMain.Selected -= TabMain_Selected;
            }

            try
            {
                this.Cursor = Cursors.WaitCursor;

                // ✅ Limpiar cache y recargar desde BD
                ModulesCache.Clear();

                LoadOverrides();
                LoadModules(); // Esto ahora cargará directo de BD

                _roleManager.ApplyVisibility(
                    tabMain, tabAdmin, tabConfig,
                    Session.TypeAut,
                    Session.EmpId ?? Session.LogonName,
                    _overrides,
                    _allModules
                );

                tabMain?.BeginInvoke(new Action(() =>
                {
                    RestoreSelectedTab(desiredTabName, desiredTabIndex);
                }));

                if (Session.TypeAut >= 4)
                {
                    if (tabMain?.SelectedTab == tabAdmin)
                        LoadAdminData();
                    else if (tabMain?.SelectedTab == tabConfig)
                        LoadConfigData();
                }

                UpdateStatus("Sistema actualizado");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al refrescar: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (tabMain != null)
                {
                    tabMain.Selected += TabMain_Selected;
                }

                this.Cursor = Cursors.Default;
                _isRefreshingAll = false;
            }
        }

        private void RestoreSelectedTab(string tabName, int fallbackIndex)
        {
            if (tabMain == null) return;

            // ✅ ESTRATEGIA 1: Intentar restaurar por nombre
            if (!string.IsNullOrWhiteSpace(tabName))
            {
                var desired = tabMain.TabPages
                    .Cast<TabPage>()
                    .FirstOrDefault(tp => string.Equals(tp.Name, tabName, StringComparison.OrdinalIgnoreCase));

                if (desired != null && desired.Visible)
                {
                    tabMain.SelectedTab = desired;
                    Debug.WriteLine($"✅ Tab restaurado por nombre: {tabName}");
                    return;
                }

                Debug.WriteLine($"⚠️ Tab '{tabName}' no disponible (invisible o eliminado)");
            }

            // ✅ ESTRATEGIA 2: Intentar restaurar por índice (si está visible)
            if (fallbackIndex >= 0 && fallbackIndex < tabMain.TabPages.Count)
            {
                var tabAtIndex = tabMain.TabPages[fallbackIndex];
                if (tabAtIndex.Visible)
                {
                    tabMain.SelectedTab = tabAtIndex;
                    Debug.WriteLine($"✅ Tab restaurado por índice: {fallbackIndex} ({tabAtIndex.Name})");
                    return;
                }
            }

            // ✅ ESTRATEGIA 3: Buscar el primer tab visible similar
            var similarTab = FindSimilarTab(tabName);
            if (similarTab != null)
            {
                tabMain.SelectedTab = similarTab;
                Debug.WriteLine($"✅ Tab similar encontrado: {similarTab.Name}");
                return;
            }

            // ✅ ESTRATEGIA 4: Dejar que WinForms seleccione el primero visible
            Debug.WriteLine("⚠️ No se pudo restaurar tab, usando selección automática");
        }


        private TabPage FindSimilarTab(string lostTabName)
        {
            if (tabMain == null || string.IsNullOrWhiteSpace(lostTabName))
                return null;

            // helper local para "contains" case-insensitive
            bool ContainsI(string text, string value)
                => text?.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0;

            // Si se perdió "Módulos TEST", intentar volver a "Módulos" (PRD)
            if (ContainsI(lostTabName, "Test"))
            {
                var prdTab = tabMain.TabPages
                    .Cast<TabPage>()
                    .FirstOrDefault(t => t.Name == "tabModulos" && t.Visible);

                if (prdTab != null) return prdTab;
            }

            // Si se perdió Admin/Config, intentar volver a Módulos o Test
            if (ContainsI(lostTabName, "Admin") || ContainsI(lostTabName, "Config"))
            {
                var modulosTab = tabMain.TabPages
                    .Cast<TabPage>()
                    .FirstOrDefault(t => (t.Name == "tabModulos" || t.Name == "tabModulosTest") && t.Visible);

                if (modulosTab != null) return modulosTab;
            }

            return null;
        }


        private void ShowAboutDialog()
        {
            string info = "Sistema de Lanzamiento de Módulos GPI\n\n" +
                         "Versión: 2.0.0\n" +
                         "Desarrollado por: IT Department\n" +
                         "© 2024 Graphic Packaging International";

            MessageBox.Show(info, "Acerca de ModuloMig",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        #endregion

        #region Public Methods
        public void Logout()
        {
            var result = MessageBox.Show("¿Está seguro que desea cerrar sesión?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.DialogResult = DialogResult.Abort;
                this.Close();
            }
        }
        #endregion

        #region Loading Spinner
        // private LoadingSpinner ShowLoadingSpinner(string message = "Cargando...")
        // {
        //     var spinner = new LoadingSpinner
        //     {
        //         LoadingText = message,
        //         Location = new Point(
        //             (this.ClientSize.Width - 150) / 2,
        //             (this.ClientSize.Height - 150) / 2
        //         ),
        //         Size = new Size(150, 150)
        //     };

        //     this.Controls.Add(spinner);
        //     spinner.BringToFront();
        //     spinner.Start();

        //     return spinner;
        // }

        // private void HideLoadingSpinner(LoadingSpinner spinner)
        // {
        //     if (spinner != null)
        //     {
        //         spinner.Stop();
        //         this.Controls.Remove(spinner);
        //         spinner.Dispose();
        //     }
        // }

        #endregion

        private void txtSearchAd_TextChanged(object sender, EventArgs e)
        {
            try
            {
                // 1. Filtrar Usuarios por Texto
                string searchName = txtSearchAd.Text.Replace("'", "''"); // Evitar errores con comillas
                string filter = $"USU_UserLog LIKE '%{searchName}%'";

                // 2. Filtrar Usuarios por Planta (si el checkbox está marcado)
                if (chkPlantFilter != null && chkPlantFilter.Checked)
                {
                    // Obtenemos el valor de la planta del ComboBox
                    var selected = cboPlantFilter.SelectedItem as dynamic;
                    int plantValue = selected?.Value ?? 0;

                    if (plantValue > 0)
                    {
                        filter += $" AND USU_UserPLant = {plantValue}";
                    }
                }

               _bsUsers.Filter = filter; 

        // 3. Filtrar Módulos en el panel de Admin según la planta seleccionada
        if (cboPlantFilter?.SelectedItem != null)
                {
                    var selected = cboPlantFilter.SelectedItem as dynamic;
                    int plantVal = selected?.Value ?? 0;

                    if (plantVal > 0)
                        _modulosBinding.Filter = $"Plant = {plantVal}"; 
            else
                        _modulosBinding.RemoveFilter();
                }

                // 4. Sincronizar la vista de Overrides (Permisos)
                 RefreshOverridesForCurrentModule();
                EjecutarBusquedaAdmin();
    }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en filtrado: " + ex.Message);
            }
        }

        private void btnServer_Click(object sender, EventArgs e)
        {
            using (var frm = new ServerConfig())
            {
                frm.ShowDialog(this);
            }

        }
    }
}