using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace Inventario
{
    public partial class Menu : Form
    {
        private readonly Inventario _inventario = new Inventario();
        private readonly CultureInfo _culturaCL = new CultureInfo("es-CL");

        public Menu()
        {
            InitializeComponent();
            InicializarFormulario();
        }

        #region Inicialización

        private void InicializarFormulario()
        {
            try
            {
                _inventario.CargarArchivo();
                ConfigurarGrilla();
                CargarDatos();
                ConfigurarValidacionesTextBox();
            }
            catch (Exception ex)
            {
                MostrarError("Error al inicializar", ex.Message);
            }
        }

        private void ConfigurarGrilla()
        {
            dgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProductos.MultiSelect = false;
            dgvProductos.ReadOnly = true;
            dgvProductos.AllowUserToAddRows = false;
            dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProductos.RowHeadersVisible = false;
        }

        private void ConfigurarValidacionesTextBox()
        {
            // Solo números en ID y Cantidad
            txtId.KeyPress += SoloNumeros_KeyPress;
            txtCantidad.KeyPress += SoloNumeros_KeyPress;
        }

        #endregion

        #region Carga y actualización de datos

        private void CargarDatos()
        {
            try
            {
                dgvProductos.DataSource = _inventario.Productos
                    .Select(p => new
                    {
                        p.Id,
                        p.Nombre,
                        Stock = p.Cantidad,
                        Estado = ObtenerEstadoProducto(p),
                        PrecioUnitario = FormatearMoneda(p.PrecioUnitario),
                        ValorStock = FormatearMoneda(p.ValorTotalStock),
                        Vendidas = p.UnidadesVendidas,
                        ValorVendido = FormatearMoneda(p.ValorTotalVendido)
                    })
                    .ToList();

                ActualizarTotales();
                ActualizarContadores();
            }
            catch (Exception ex)
            {
                MostrarError("Error al cargar datos", ex.Message);
            }
        }

        private void ActualizarTotales()
        {
            lblTotal.Text = $"Valor total del inventario: {FormatearMoneda(_inventario.CalcularValorTotalInventario())}";
            lblIngresos.Text = $"Ingresos de esta semana: {FormatearMoneda(_inventario.IngresosSemana)}";
        }

        private void ActualizarContadores()
        {
            int productosAgotados = _inventario.ObtenerProductosAgotados().Count;
            int stockBajo = _inventario.ObtenerProductosStockBajo().Count;

            this.Text = $"Inventario - {_inventario.CantidadTiposProductos} productos | {_inventario.CantidadTotalUnidades} unidades";

            if (productosAgotados > 0 || stockBajo > 0)
            {
                string alerta = "";
                if (productosAgotados > 0) alerta += $"{productosAgotados} agotado(s) ";
                if (stockBajo > 0) alerta += $"{stockBajo} stock bajo ";
                this.Text += $" ⚠️ {alerta.Trim()}";
            }
        }

        private string ObtenerEstadoProducto(Producto p)
        {
            if (p.Cantidad == 0) return "❌ Agotado";
            if (p.Cantidad <= 5) return "⚠️ Stock bajo";
            return "✅ Disponible";
        }

        #endregion

        #region Formateo y parseo

        private string FormatearMoneda(decimal valor)
        {
            return valor.ToString("C0", _culturaCL);
        }

        private decimal ParsearPrecio(string texto)
        {
            string limpio = texto.Replace("$", "").Replace(".", "").Replace(",", "").Trim();

            if (string.IsNullOrWhiteSpace(limpio))
                throw new ArgumentException("El precio no puede estar vacío.");

            if (!decimal.TryParse(limpio, out decimal precio) || precio < 0)
                throw new ArgumentException("El precio debe ser un número válido mayor o igual a cero.");

            return precio;
        }

        #endregion

        #region Validación

        private void LimpiarCampos()
        {
            txtId.Clear();
            txtNombre.Clear();
            txtCantidad.Clear();
            txtPrecio.Clear();
            txtId.Focus();
        }

        private (int id, string nombre, int cantidad, decimal precio) ValidarDatosFormulario()
        {
            if (!int.TryParse(txtId.Text, out int id) || id <= 0)
                throw new ArgumentException("El ID debe ser un número entero mayor a cero.");

            string nombre = txtNombre.Text.Trim();
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("Debe ingresar un nombre para el producto.");

            if (nombre.Length < 3)
                throw new ArgumentException("El nombre debe tener al menos 3 caracteres.");

            if (!int.TryParse(txtCantidad.Text, out int cantidad) || cantidad < 0)
                throw new ArgumentException("La cantidad debe ser un número entero mayor o igual a cero.");

            decimal precio = ParsearPrecio(txtPrecio.Text);

            return (id, nombre, cantidad, precio);
        }

        #endregion

        #region Operaciones CRUD

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                var (id, nombre, cantidad, precio) = ValidarDatosFormulario();

                var nuevo = new Producto
                {
                    Id = id,
                    Nombre = nombre,
                    Cantidad = cantidad,
                    PrecioUnitario = precio,
                    UnidadesVendidas = 0
                };

                _inventario.Agregar(nuevo);
                _inventario.GuardarArchivo();

                CargarDatos();
                LimpiarCampos();
                MostrarExito($"Producto '{nombre}' agregado correctamente.");
            }
            catch (ArgumentException ex)
            {
                MostrarAdvertencia("Datos inválidos", ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                MostrarAdvertencia("Operación inválida", ex.Message);
            }
            catch (Exception ex)
            {
                MostrarError("Error al agregar", ex.Message);
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                var (id, nombre, cantidad, precio) = ValidarDatosFormulario();

                var producto = _inventario.Buscar(id);
                if (producto == null)
                    throw new InvalidOperationException($"No existe un producto con el ID {id}.");

                var modificado = new Producto
                {
                    Id = id,
                    Nombre = nombre,
                    Cantidad = cantidad,
                    PrecioUnitario = precio
                };

                _inventario.Modificar(modificado);
                _inventario.GuardarArchivo();

                CargarDatos();
                LimpiarCampos();
                MostrarExito($"Producto '{nombre}' modificado correctamente.");
            }
            catch (ArgumentException ex)
            {
                MostrarAdvertencia("Datos inválidos", ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                MostrarAdvertencia("Operación inválida", ex.Message);
            }
            catch (Exception ex)
            {
                MostrarError("Error al modificar", ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtId.Text, out int id) || id <= 0)
                    throw new ArgumentException("Debe ingresar un ID válido para eliminar.");

                var producto = _inventario.Buscar(id);
                if (producto == null)
                    throw new InvalidOperationException($"No existe un producto con el ID {id}.");

                var resultado = MessageBox.Show(
                    $"¿Está seguro de eliminar el producto '{producto.Nombre}'?\n\nEsta acción no se puede deshacer.",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (resultado != DialogResult.Yes)
                    return;

                _inventario.Eliminar(id);
                _inventario.GuardarArchivo();

                CargarDatos();
                LimpiarCampos();
                MostrarExito($"Producto '{producto.Nombre}' eliminado correctamente.");
            }
            catch (ArgumentException ex)
            {
                MostrarAdvertencia("Datos inválidos", ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                MostrarAdvertencia("Operación inválida", ex.Message);
            }
            catch (Exception ex)
            {
                MostrarError("Error al eliminar", ex.Message);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtId.Text, out int id) || id <= 0)
                    throw new ArgumentException("Debe ingresar un ID válido para buscar.");

                var p = _inventario.Buscar(id);

                if (p == null)
                {
                    MessageBox.Show(
                        $"No se encontró ningún producto con el ID {id}.",
                        "Producto no encontrado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                // Cargar datos en los campos
                txtNombre.Text = p.Nombre;
                txtCantidad.Text = p.Cantidad.ToString();
                txtPrecio.Text = FormatearMoneda(p.PrecioUnitario);

                // Mostrar información detallada
                string mensaje =
                    $"📦 INFORMACIÓN DEL PRODUCTO\n\n" +
                    $"🆔 ID: {p.Id}\n" +
                    $"📝 Nombre: {p.Nombre}\n" +
                    $"📊 Stock actual: {p.Cantidad} unidades\n" +
                    $"📗 Estado: {ObtenerEstadoProducto(p)}\n" +
                    $"💵 Precio unitario: {FormatearMoneda(p.PrecioUnitario)}\n" +
                    $"💰 Valor total en stock: {FormatearMoneda(p.ValorTotalStock)}\n\n" +
                    $"📈 ESTADÍSTICAS DE VENTAS\n" +
                    $"🛒 Unidades vendidas: {p.UnidadesVendidas}\n" +
                    $"💸 Ingresos generados: {FormatearMoneda(p.ValorTotalVendido)}";

                MessageBox.Show(mensaje, "Producto encontrado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ArgumentException ex)
            {
                MostrarAdvertencia("Datos inválidos", ex.Message);
            }
            catch (Exception ex)
            {
                MostrarError("Error al buscar", ex.Message);
            }
        }

        #endregion

        #region Ventas

        private void btnVender_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvProductos.SelectedRows.Count == 0)
                    throw new InvalidOperationException("Debe seleccionar un producto de la tabla para vender.");

                int id = Convert.ToInt32(dgvProductos.SelectedRows[0].Cells["Id"].Value);
                var producto = _inventario.Buscar(id);

                if (producto == null)
                    throw new InvalidOperationException("El producto seleccionado no existe.");

                if (producto.EstaAgotado)
                    throw new InvalidOperationException($"El producto '{producto.Nombre}' está agotado.");

                // Solicitar cantidad a vender
                int cantidadVender = SolicitarCantidadVenta(producto);
                if (cantidadVender <= 0) return;

                // Confirmar venta
                var confirmacion = MessageBox.Show(
                    $"¿Confirmar venta?\n\n" +
                    $"Producto: {producto.Nombre}\n" +
                    $"Cantidad: {cantidadVender} unidades\n" +
                    $"Precio unitario: {FormatearMoneda(producto.PrecioUnitario)}\n" +
                    $"Total: {FormatearMoneda(cantidadVender * producto.PrecioUnitario)}",
                    "Confirmar venta",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirmacion != DialogResult.Yes)
                    return;

                // Registrar venta
                decimal montoVenta = _inventario.RegistrarVenta(id, cantidadVender);
                _inventario.GuardarArchivo();

                CargarDatos();
                MostrarExito($"Venta registrada: {cantidadVender} unidades de '{producto.Nombre}'\nTotal: {FormatearMoneda(montoVenta)}");
            }
            catch (InvalidOperationException ex)
            {
                MostrarAdvertencia("Operación inválida", ex.Message);
            }
            catch (Exception ex)
            {
                MostrarError("Error al vender", ex.Message);
            }
        }

        private int SolicitarCantidadVenta(Producto producto)
        {
            using (Form ventana = new Form())
            {
                ventana.Text = "Registrar venta";
                ventana.Width = 350;
                ventana.Height = 200;
                ventana.FormBorderStyle = FormBorderStyle.FixedDialog;
                ventana.StartPosition = FormStartPosition.CenterParent;
                ventana.MaximizeBox = false;
                ventana.MinimizeBox = false;

                Label lblInfo = new Label
                {
                    Text = $"Producto: {producto.Nombre}\nStock disponible: {producto.Cantidad} unidades\n\nCantidad a vender:",
                    Left = 20,
                    Top = 20,
                    Width = 300,
                    Height = 70
                };

                TextBox txtCantidad = new TextBox
                {
                    Left = 20,
                    Top = 95,
                    Width = 300
                };
                txtCantidad.KeyPress += SoloNumeros_KeyPress;

                Button btnAceptar = new Button
                {
                    Text = "Aceptar",
                    Left = 130,
                    Top = 125,
                    Width = 90,
                    DialogResult = DialogResult.OK
                };

                Button btnCancelar = new Button
                {
                    Text = "Cancelar",
                    Left = 230,
                    Top = 125,
                    Width = 90,
                    DialogResult = DialogResult.Cancel
                };

                ventana.Controls.AddRange(new Control[] { lblInfo, txtCantidad, btnAceptar, btnCancelar });
                ventana.AcceptButton = btnAceptar;
                ventana.CancelButton = btnCancelar;

                if (ventana.ShowDialog() != DialogResult.OK)
                    return 0;

                if (!int.TryParse(txtCantidad.Text, out int cantidad) || cantidad <= 0)
                {
                    MostrarAdvertencia("Cantidad inválida", "Debe ingresar una cantidad mayor a cero.");
                    return 0;
                }

                if (cantidad > producto.Cantidad)
                {
                    MostrarAdvertencia("Stock insuficiente", $"Stock disponible: {producto.Cantidad} unidades.\nSolicitado: {cantidad} unidades.");
                    return 0;
                }

                return cantidad;
            }
        }

        #endregion

        #region Utilidades

        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            var resultado = MessageBox.Show(
                "⚠️ ADVERTENCIA ⚠️\n\n" +
                "Esta acción eliminará:\n" +
                "• Todos los productos del inventario\n" +
                "• Todas las estadísticas de ventas\n" +
                "• Los ingresos de la semana\n\n" +
                "Esta acción NO se puede deshacer.\n\n" +
                "¿Está completamente seguro de continuar?",
                "Confirmar reinicio completo",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (resultado != DialogResult.Yes)
                return;

            try
            {
                _inventario.ReiniciarInventario();
                _inventario.GuardarArchivo();
                CargarDatos();
                LimpiarCampos();
                MostrarExito("Inventario reiniciado completamente.");
            }
            catch (Exception ex)
            {
                MostrarError("Error al reiniciar", ex.Message);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        #endregion

        #region Eventos del DataGridView

        private void dgvProductos_MouseClick(object sender, MouseEventArgs e)
        {
            try
            {
                if (dgvProductos.CurrentRow == null) return;

                int id = Convert.ToInt32(dgvProductos.CurrentRow.Cells["Id"].Value);
                var producto = _inventario.Buscar(id);

                if (producto == null) return;

                txtId.Text = producto.Id.ToString();
                txtNombre.Text = producto.Nombre;
                txtCantidad.Text = producto.Cantidad.ToString();
                txtPrecio.Text = FormatearMoneda(producto.PrecioUnitario);
            }
            catch { }
        }

        #endregion

        #region Validaciones de entrada

        private void SoloNumeros_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        #endregion

        #region Mensajes al usuario

        private void MostrarExito(string mensaje)
        {
            MessageBox.Show(mensaje, "Operación exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void MostrarAdvertencia(string titulo, string mensaje)
        {
            MessageBox.Show(mensaje, titulo, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void MostrarError(string titulo, string mensaje)
        {
            MessageBox.Show(mensaje, titulo, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        #endregion

        #region Eventos del formulario

        private void Menu_FormClosing(object sender, FormClosingEventArgs e)
        {
            var resultado = MessageBox.Show(
                "¿Está seguro de cerrar la aplicación?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resultado == DialogResult.No)
                e.Cancel = true;
        }

        #endregion
    }
}