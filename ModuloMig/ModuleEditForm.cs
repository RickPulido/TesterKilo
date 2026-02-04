using System;
using System.Windows.Forms;
using ModuloMig.Modelo;

namespace ModuloMig
{
    /// <summary>
    /// Formulario para editar módulos.
    /// </summary>
    public class ModuleEditForm : Form
    {
        public ModuleDef Module { get; private set; }

        public ModuleEditForm(ModuleDef module)
        {
            Module = module ?? new ModuleDef();
            InitializeComponent();
            LoadModuleData();
        }

        private void InitializeComponent()
        {
            this.Text = Module?.ButtonName != null ? "Editar Módulo" : "Nuevo Módulo";
            this.Size = new System.Drawing.Size(500, 400);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // Add basic controls
            var lblName = new Label { Text = "Nombre:", Location = new System.Drawing.Point(20, 30), AutoSize = true };
            var txtName = new TextBox { Location = new System.Drawing.Point(120, 27), Size = new System.Drawing.Size(340, 23), Name = "txtName" };

            var lblPath = new Label { Text = "Ruta Ejecutable:", Location = new System.Drawing.Point(20, 60), AutoSize = true };
            var txtPath = new TextBox { Location = new System.Drawing.Point(120, 57), Size = new System.Drawing.Size(340, 23), Name = "txtPath" };

            var btnSave = new Button { Text = "Guardar", Location = new System.Drawing.Point(280, 320), Size = new System.Drawing.Size(80, 30), DialogResult = DialogResult.OK };
            var btnCancel = new Button { Text = "Cancelar", Location = new System.Drawing.Point(380, 320), Size = new System.Drawing.Size(80, 30), DialogResult = DialogResult.Cancel };

            btnSave.Click += (s, e) => SaveModule();

            this.Controls.AddRange(new Control[] { lblName, txtName, lblPath, txtPath, btnSave, btnCancel });
            this.AcceptButton = btnSave;
            this.CancelButton = btnCancel;
        }

        private void LoadModuleData()
        {
            if (Module != null && !string.IsNullOrEmpty(Module.ButtonName))
            {
                var txtName = this.Controls.Find("txtName", true);
                var txtPath = this.Controls.Find("txtPath", true);
                if (txtName.Length > 0) ((TextBox)txtName[0]).Text = Module.Name;
                if (txtPath.Length > 0) ((TextBox)txtPath[0]).Text = Module.ExePath;
            }
        }

        private void SaveModule()
        {
            var txtName = this.Controls.Find("txtName", true);
            var txtPath = this.Controls.Find("txtPath", true);

            Module.Name = txtName.Length > 0 ? ((TextBox)txtName[0]).Text : "";
            Module.ExePath = txtPath.Length > 0 ? ((TextBox)txtPath[0]).Text : "";

            if (string.IsNullOrEmpty(Module.ButtonName))
            {
                Module.ButtonName = "btn" + Module.Name.Replace(" ", "");
            }
        }
    }
}
