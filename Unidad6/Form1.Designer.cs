namespace Unidad6
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private TableLayoutPanel layoutPrincipal;
        private GroupBox grpDatos;
        private Label lblNombre;
        private Label lblTelefono;
        private Label lblCorreo;
        private TextBox txtNombre;
        private TextBox txtTelefono;
        private TextBox txtCorreo;
        private Button btnAgregar;
        private Button btnGuardar;
        private Button btnLeer;
        private Button btnLimpiar;
        private DataGridView dgvContactos;
        private TextBox txtMensajes;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            layoutPrincipal = new TableLayoutPanel();
            grpDatos = new GroupBox();
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblTelefono = new Label();
            txtTelefono = new TextBox();
            lblCorreo = new Label();
            txtCorreo = new TextBox();
            btnAgregar = new Button();
            btnGuardar = new Button();
            btnLeer = new Button();
            btnLimpiar = new Button();
            dgvContactos = new DataGridView();
            txtMensajes = new TextBox();
            layoutPrincipal.SuspendLayout();
            grpDatos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvContactos).BeginInit();
            SuspendLayout();

            layoutPrincipal.ColumnCount = 1;
            layoutPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutPrincipal.Controls.Add(grpDatos, 0, 0);
            layoutPrincipal.Controls.Add(dgvContactos, 0, 1);
            layoutPrincipal.Controls.Add(txtMensajes, 0, 2);
            layoutPrincipal.Dock = DockStyle.Fill;
            layoutPrincipal.Location = new Point(0, 0);
            layoutPrincipal.Name = "layoutPrincipal";
            layoutPrincipal.Padding = new Padding(14);
            layoutPrincipal.RowCount = 3;
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 165F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 60F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));
            layoutPrincipal.Size = new Size(860, 560);
            layoutPrincipal.TabIndex = 0;

            grpDatos.Controls.Add(lblNombre);
            grpDatos.Controls.Add(txtNombre);
            grpDatos.Controls.Add(lblTelefono);
            grpDatos.Controls.Add(txtTelefono);
            grpDatos.Controls.Add(lblCorreo);
            grpDatos.Controls.Add(txtCorreo);
            grpDatos.Controls.Add(btnAgregar);
            grpDatos.Controls.Add(btnGuardar);
            grpDatos.Controls.Add(btnLeer);
            grpDatos.Controls.Add(btnLimpiar);
            grpDatos.Dock = DockStyle.Fill;
            grpDatos.Location = new Point(17, 17);
            grpDatos.Name = "grpDatos";
            grpDatos.Size = new Size(826, 159);
            grpDatos.TabIndex = 0;
            grpDatos.TabStop = false;
            grpDatos.Text = "Agenda de contactos con archivo binario";

            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(18, 32);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(54, 15);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Nombre";

            txtNombre.Location = new Point(18, 55);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(210, 23);
            txtNombre.TabIndex = 1;

            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(248, 32);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(52, 15);
            lblTelefono.TabIndex = 2;
            lblTelefono.Text = "Telefono";

            txtTelefono.Location = new Point(248, 55);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(155, 23);
            txtTelefono.TabIndex = 3;

            lblCorreo.AutoSize = true;
            lblCorreo.Location = new Point(423, 32);
            lblCorreo.Name = "lblCorreo";
            lblCorreo.Size = new Size(43, 15);
            lblCorreo.TabIndex = 4;
            lblCorreo.Text = "Correo";

            txtCorreo.Location = new Point(423, 55);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(230, 23);
            txtCorreo.TabIndex = 5;

            btnAgregar.Location = new Point(18, 102);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(100, 32);
            btnAgregar.TabIndex = 6;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;

            btnGuardar.Location = new Point(130, 102);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(120, 32);
            btnGuardar.TabIndex = 7;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;

            btnLeer.Location = new Point(262, 102);
            btnLeer.Name = "btnLeer";
            btnLeer.Size = new Size(110, 32);
            btnLeer.TabIndex = 8;
            btnLeer.Text = "Leer";
            btnLeer.UseVisualStyleBackColor = true;
            btnLeer.Click += btnLeer_Click;

            btnLimpiar.Location = new Point(384, 102);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(100, 32);
            btnLimpiar.TabIndex = 9;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;

            dgvContactos.AllowUserToAddRows = false;
            dgvContactos.AllowUserToDeleteRows = false;
            dgvContactos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvContactos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvContactos.Dock = DockStyle.Fill;
            dgvContactos.Location = new Point(17, 182);
            dgvContactos.Name = "dgvContactos";
            dgvContactos.ReadOnly = true;
            dgvContactos.RowHeadersVisible = false;
            dgvContactos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvContactos.Size = new Size(826, 222);
            dgvContactos.TabIndex = 1;

            txtMensajes.Dock = DockStyle.Fill;
            txtMensajes.Location = new Point(17, 410);
            txtMensajes.Multiline = true;
            txtMensajes.Name = "txtMensajes";
            txtMensajes.ReadOnly = true;
            txtMensajes.ScrollBars = ScrollBars.Vertical;
            txtMensajes.Size = new Size(826, 133);
            txtMensajes.TabIndex = 2;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(860, 560);
            Controls.Add(layoutPrincipal);
            MinimumSize = new Size(780, 500);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Unidad 6 - Agenda Binaria";
            layoutPrincipal.ResumeLayout(false);
            layoutPrincipal.PerformLayout();
            grpDatos.ResumeLayout(false);
            grpDatos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvContactos).EndInit();
            ResumeLayout(false);
        }
    }
}
