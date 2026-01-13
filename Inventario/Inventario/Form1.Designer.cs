using System.Drawing;
using System.Windows.Forms;

namespace Inventario
{
    partial class Menu
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            // Inicializar componentes
            this.lblTotal = new Label();
            this.lblIngresos = new Label();
            this.dgvProductos = new DataGridView();
            this.btnBuscar = new Button();
            this.btnEliminar = new Button();
            this.btnModificar = new Button();
            this.btnAgregar = new Button();
            this.btnVender = new Button();
            this.txtPrecio = new TextBox();
            this.lblPrecio = new Label();
            this.txtCantidad = new TextBox();
            this.lblCantidad = new Label();
            this.txtNombre = new TextBox();
            this.lblNombre = new Label();
            this.txtId = new TextBox();
            this.lblId = new Label();
            this.btnReiniciar = new Button();
            this.panelTop = new Panel();
            this.lblTitulo = new Label();
            this.btnLimpiar = new Button();
            this.panelForm = new Panel();
            this.panelBotones = new Panel();

            ((System.ComponentModel.ISupportInitialize)(this.dgvProductos)).BeginInit();
            this.panelTop.SuspendLayout();
            this.panelForm.SuspendLayout();
            this.panelBotones.SuspendLayout();
            this.SuspendLayout();

            // ===============================
            //   PANEL SUPERIOR (HEADER)
            // ===============================
            this.panelTop.BackColor = Color.FromArgb(25, 118, 210);
            this.panelTop.Controls.Add(this.lblTitulo);
            this.panelTop.Dock = DockStyle.Top;
            this.panelTop.Location = new Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new Size(900, 70);
            this.panelTop.TabIndex = 0;

            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.lblTitulo.ForeColor = Color.White;
            this.lblTitulo.Location = new Point(30, 18);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new Size(330, 41);
            this.lblTitulo.Text = "📦 Gestión de Inventario";

            // ===============================
            //   PANEL FORMULARIO
            // ===============================
            this.panelForm.BackColor = Color.White;
            this.panelForm.BorderStyle = BorderStyle.FixedSingle;
            this.panelForm.Location = new Point(30, 90);
            this.panelForm.Name = "panelForm";
            this.panelForm.Size = new Size(840, 150);
            this.panelForm.Controls.Add(this.lblId);
            this.panelForm.Controls.Add(this.txtId);
            this.panelForm.Controls.Add(this.lblNombre);
            this.panelForm.Controls.Add(this.txtNombre);
            this.panelForm.Controls.Add(this.lblCantidad);
            this.panelForm.Controls.Add(this.txtCantidad);
            this.panelForm.Controls.Add(this.lblPrecio);
            this.panelForm.Controls.Add(this.txtPrecio);

            // Labels y TextBoxes del formulario
            this.lblId.AutoSize = true;
            this.lblId.Font = new Font("Segoe UI", 10F);
            this.lblId.Location = new Point(20, 20);
            this.lblId.Text = "ID del producto:";

            this.txtId.Font = new Font("Segoe UI", 10F);
            this.txtId.Location = new Point(190, 17);
            this.txtId.Name = "txtId";
            this.txtId.Size = new Size(120, 30);
            this.txtId.TabIndex = 1;

            this.lblNombre.AutoSize = true;
            this.lblNombre.Font = new Font("Segoe UI", 10F);
            this.lblNombre.Location = new Point(20, 65);
            this.lblNombre.Text = "Nombre:";

            this.txtNombre.Font = new Font("Segoe UI", 10F);
            this.txtNombre.Location = new Point(190, 62);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new Size(620, 30);
            this.txtNombre.TabIndex = 2;

            this.lblCantidad.AutoSize = true;
            this.lblCantidad.Font = new Font("Segoe UI", 10F);
            this.lblCantidad.Location = new Point(20, 110);
            this.lblCantidad.Text = "Cantidad en stock:";

            this.txtCantidad.Font = new Font("Segoe UI", 10F);
            this.txtCantidad.Location = new Point(190, 107);
            this.txtCantidad.Name = "txtCantidad";
            this.txtCantidad.Size = new Size(120, 30);
            this.txtCantidad.TabIndex = 3;

            this.lblPrecio.AutoSize = true;
            this.lblPrecio.Font = new Font("Segoe UI", 10F);
            this.lblPrecio.Location = new Point(380, 110);
            this.lblPrecio.Text = "Precio (CLP):";

            this.txtPrecio.Font = new Font("Segoe UI", 10F);
            this.txtPrecio.Location = new Point(500, 107);
            this.txtPrecio.Name = "txtPrecio";
            this.txtPrecio.Size = new Size(150, 30);
            this.txtPrecio.TabIndex = 4;

            // ===============================
            //   PANEL BOTONES
            // ===============================
            this.panelBotones.BackColor = Color.Transparent;
            this.panelBotones.Location = new Point(30, 255);
            this.panelBotones.Name = "panelBotones";
            this.panelBotones.Size = new Size(840, 50);
            this.panelBotones.Controls.Add(this.btnAgregar);
            this.panelBotones.Controls.Add(this.btnModificar);
            this.panelBotones.Controls.Add(this.btnEliminar);
            this.panelBotones.Controls.Add(this.btnBuscar);
            this.panelBotones.Controls.Add(this.btnVender);
            this.panelBotones.Controls.Add(this.btnLimpiar);

            // Configuración de botones
            ConfigurarBoton(this.btnAgregar, "➕ Agregar", Color.FromArgb(0, 150, 136), 0, 5);
            ConfigurarBoton(this.btnModificar, "✏️ Modificar", Color.FromArgb(33, 150, 243), 140, 6);
            ConfigurarBoton(this.btnEliminar, "🗑️ Eliminar", Color.FromArgb(244, 67, 54), 280, 7);
            ConfigurarBoton(this.btnBuscar, "🔍 Buscar", Color.FromArgb(255, 193, 7), 420, 8);
            ConfigurarBoton(this.btnVender, "💰 Vender", Color.FromArgb(76, 175, 80), 560, 9);
            ConfigurarBoton(this.btnLimpiar, "🧹 Limpiar", Color.FromArgb(120, 144, 156), 700, 10);

            // Asignar eventos
            this.btnAgregar.Click += btnAgregar_Click;
            this.btnModificar.Click += btnModificar_Click;
            this.btnEliminar.Click += btnEliminar_Click;
            this.btnBuscar.Click += btnBuscar_Click;
            this.btnVender.Click += btnVender_Click;
            this.btnLimpiar.Click += btnLimpiar_Click;

            // ===============================
            //   DATAGRIDVIEW
            // ===============================
            this.dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProductos.BackgroundColor = Color.White;
            this.dgvProductos.BorderStyle = BorderStyle.None;
            this.dgvProductos.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvProductos.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            this.dgvProductos.Location = new Point(30, 320);
            this.dgvProductos.Name = "dgvProductos";
            this.dgvProductos.ReadOnly = true;
            this.dgvProductos.RowHeadersVisible = false;
            this.dgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvProductos.Size = new Size(840, 200);
            this.dgvProductos.TabIndex = 11;
            this.dgvProductos.TabStop = false;
            this.dgvProductos.MouseClick += dgvProductos_MouseClick;

            // Estilo del encabezado
            this.dgvProductos.EnableHeadersVisualStyles = false;
            this.dgvProductos.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(25, 118, 210);
            this.dgvProductos.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            this.dgvProductos.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.dgvProductos.ColumnHeadersHeight = 40;
            this.dgvProductos.ColumnHeadersDefaultCellStyle.Padding = new Padding(5);

            // Estilo de las celdas
            this.dgvProductos.DefaultCellStyle.BackColor = Color.White;
            this.dgvProductos.DefaultCellStyle.ForeColor = Color.FromArgb(33, 33, 33);
            this.dgvProductos.DefaultCellStyle.SelectionBackColor = Color.FromArgb(210, 230, 255);
            this.dgvProductos.DefaultCellStyle.SelectionForeColor = Color.Black;
            this.dgvProductos.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            this.dgvProductos.RowTemplate.Height = 32;

            // Filas alternadas
            this.dgvProductos.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);

            // ===============================
            //   LABELS INFERIORES
            // ===============================
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblTotal.ForeColor = Color.FromArgb(33, 33, 33);
            this.lblTotal.Location = new Point(30, 540);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Text = "Valor total del inventario: $0";

            this.lblIngresos.AutoSize = true;
            this.lblIngresos.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblIngresos.ForeColor = Color.FromArgb(27, 94, 32);
            this.lblIngresos.Location = new Point(30, 570);
            this.lblIngresos.Name = "lblIngresos";
            this.lblIngresos.Text = "Ingresos de esta semana: $0";

            // ===============================
            //   BOTÓN REINICIAR
            // ===============================
            this.btnReiniciar.BackColor = Color.FromArgb(183, 28, 28);
            this.btnReiniciar.FlatStyle = FlatStyle.Flat;
            this.btnReiniciar.FlatAppearance.BorderSize = 0;
            this.btnReiniciar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnReiniciar.ForeColor = Color.White;
            this.btnReiniciar.Location = new Point(730, 555);
            this.btnReiniciar.Name = "btnReiniciar";
            this.btnReiniciar.Size = new Size(140, 45);
            this.btnReiniciar.TabIndex = 12;
            this.btnReiniciar.Text = "🔄 Reiniciar Todo";
            this.btnReiniciar.UseVisualStyleBackColor = false;
            this.btnReiniciar.Click += btnReiniciar_Click;
            this.btnReiniciar.Cursor = Cursors.Hand;

            // ===============================
            //   CONFIGURACIÓN DEL FORM
            // ===============================
            this.AutoScaleDimensions = new SizeF(9F, 23F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(245, 245, 245);
            this.ClientSize = new Size(900, 620);
            this.Controls.Add(this.btnReiniciar);
            this.Controls.Add(this.lblIngresos);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.dgvProductos);
            this.Controls.Add(this.panelBotones);
            this.Controls.Add(this.panelForm);
            this.Controls.Add(this.panelTop);
            this.Font = new Font("Segoe UI", 10F);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Menu";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Gestión de Inventario";
            this.FormClosing += Menu_FormClosing;

            ((System.ComponentModel.ISupportInitialize)(this.dgvProductos)).EndInit();
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.panelForm.ResumeLayout(false);
            this.panelForm.PerformLayout();
            this.panelBotones.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        /// <summary>
        /// Configura un botón con estilo uniforme.
        /// </summary>
        private void ConfigurarBoton(Button btn, string texto, Color color, int x, int tabIndex)
        {
            btn.BackColor = color;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI Semibold", 10F);
            btn.ForeColor = color.GetBrightness() > 0.5 ? Color.Black : Color.White;
            btn.Location = new Point(x, 8);
            btn.Size = new Size(130, 38);
            btn.TabIndex = tabIndex;
            btn.Text = texto;
            btn.UseVisualStyleBackColor = false;
            btn.Cursor = Cursors.Hand;

            // Efecto hover
            btn.MouseEnter += (s, e) => {
                btn.BackColor = ControlPaint.Light(color, 0.1f);
            };
            btn.MouseLeave += (s, e) => {
                btn.BackColor = color;
            };
        }

        #endregion

        // Declaración de componentes
        private Label lblTotal;
        private Label lblIngresos;
        private DataGridView dgvProductos;
        private Button btnBuscar;
        private Button btnEliminar;
        private Button btnModificar;
        private Button btnAgregar;
        private Button btnVender;
        private TextBox txtPrecio;
        private Label lblPrecio;
        private TextBox txtCantidad;
        private Label lblCantidad;
        private TextBox txtNombre;
        private Label lblNombre;
        private TextBox txtId;
        private Label lblId;
        private Button btnReiniciar;
        private Panel panelTop;
        private Label lblTitulo;
        private Button btnLimpiar;
        private Panel panelForm;
        private Panel panelBotones;
    }
}