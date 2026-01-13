using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;

namespace Inventario
{
    public class Inventario
    {
        private const string ARCHIVO_DATOS = "inventario.json";
        private readonly object _lockObject = new object();

        public List<Producto> Productos { get; private set; } = new List<Producto>();

        public decimal IngresosSemana { get; set; }

        public int CantidadTiposProductos => Productos.Count;

        public int CantidadTotalUnidades => Productos.Sum(p => p.Cantidad);

        public Inventario()
        {
            IngresosSemana = 0m;
        }

        #region Persistencia

        public void CargarArchivo()
        {
            lock (_lockObject)
            {
                if (!File.Exists(ARCHIVO_DATOS))
                {
                    InicializarInventarioVacio();
                    return;
                }

                try
                {
                    string json = File.ReadAllText(ARCHIVO_DATOS);
                    var data = JsonConvert.DeserializeObject<InventarioData>(json);

                    if (data != null)
                    {
                        Productos = data.Productos ?? new List<Producto>();
                        IngresosSemana = data.IngresosSemana < 0 ? 0 : data.IngresosSemana;

                        // Validar integridad de datos
                        ValidarProductos();
                    }
                    else
                    {
                        InicializarInventarioVacio();
                    }
                }
                catch (JsonException ex)
                {
                    throw new InvalidOperationException("El archivo de inventario está corrupto.", ex);
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException("Error al cargar el inventario.", ex);
                }
            }
        }

        public void GuardarArchivo()
        {
            lock (_lockObject)
            {
                try
                {
                    var data = new InventarioData
                    {
                        Productos = Productos,
                        IngresosSemana = IngresosSemana
                    };

                    string json = JsonConvert.SerializeObject(data, Formatting.Indented);

                    // Guardar con archivo temporal para evitar corrupción
                    string archivoTemporal = ARCHIVO_DATOS + ".tmp";
                    File.WriteAllText(archivoTemporal, json);

                    if (File.Exists(ARCHIVO_DATOS))
                        File.Delete(ARCHIVO_DATOS);

                    File.Move(archivoTemporal, ARCHIVO_DATOS);
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException("Error al guardar el inventario.", ex);
                }
            }
        }

        #endregion

        #region Operaciones CRUD

        public void Agregar(Producto producto)
        {
            if (producto == null)
                throw new ArgumentNullException(nameof(producto));

            if (string.IsNullOrWhiteSpace(producto.Nombre))
                throw new ArgumentException("El nombre del producto no puede estar vacío.");

            if (ExisteProducto(producto.Id))
                throw new InvalidOperationException($"Ya existe un producto con el ID {producto.Id}.");

            Productos.Add(producto);
        }

        public void Modificar(Producto productoModificado)
        {
            if (productoModificado == null)
                throw new ArgumentNullException(nameof(productoModificado));

            var producto = Buscar(productoModificado.Id);
            if (producto == null)
                throw new InvalidOperationException($"No existe un producto con el ID {productoModificado.Id}.");

            if (string.IsNullOrWhiteSpace(productoModificado.Nombre))
                throw new ArgumentException("El nombre del producto no puede estar vacío.");

            // Mantener las ventas al modificar
            int ventasAnteriores = producto.UnidadesVendidas;

            producto.Nombre = productoModificado.Nombre.Trim();
            producto.Cantidad = productoModificado.Cantidad;
            producto.PrecioUnitario = productoModificado.PrecioUnitario;
            producto.UnidadesVendidas = ventasAnteriores;
        }

        public void Eliminar(int id)
        {
            var producto = Buscar(id);
            if (producto == null)
                throw new InvalidOperationException($"No existe un producto con el ID {id}.");

            Productos.Remove(producto);
        }

        public Producto Buscar(int id)
        {
            return Productos.FirstOrDefault(p => p.Id == id);
        }

        public bool ExisteProducto(int id)
        {
            return Productos.Any(p => p.Id == id);
        }

        #endregion

        #region Ventas

        public decimal RegistrarVenta(int idProducto, int cantidad)
        {
            var producto = Buscar(idProducto);
            if (producto == null)
                throw new InvalidOperationException($"No existe un producto con el ID {idProducto}.");

            decimal montoVenta = producto.RegistrarVenta(cantidad);
            IngresosSemana += montoVenta;

            return montoVenta;
        }

        public void ReiniciarIngresosSemana()
        {
            IngresosSemana = 0;
        }

        public void ReiniciarEstadisticasVentas()
        {
            foreach (var producto in Productos)
            {
                producto.ReiniciarVentas();
            }
            IngresosSemana = 0;
        }

        #endregion

        #region Cálculos

        public decimal CalcularValorTotalInventario()
        {
            return Productos.Sum(p => p.ValorTotalStock);
        }

        public decimal CalcularValorTotalVendido()
        {
            return Productos.Sum(p => p.ValorTotalVendido);
        }

        public List<Producto> ObtenerProductosStockBajo(int umbral = 5)
        {
            return Productos.Where(p => p.Cantidad > 0 && p.Cantidad <= umbral).ToList();
        }

        public List<Producto> ObtenerProductosAgotados()
        {
            return Productos.Where(p => p.EstaAgotado).ToList();
        }

        public List<Producto> ObtenerProductosMasVendidos(int cantidad = 5)
        {
            return Productos
                .OrderByDescending(p => p.UnidadesVendidas)
                .Take(cantidad)
                .ToList();
        }

        #endregion

        #region Utilidades privadas

        private void InicializarInventarioVacio()
        {
            Productos = new List<Producto>();
            IngresosSemana = 0m;
        }

        private void ValidarProductos()
        {
            foreach (var producto in Productos)
            {
                // Asegurar valores no negativos
                if (producto.Cantidad < 0) producto.Cantidad = 0;
                if (producto.UnidadesVendidas < 0) producto.UnidadesVendidas = 0;
                if (producto.PrecioUnitario < 0) producto.PrecioUnitario = 0;
                if (string.IsNullOrEmpty(producto.Nombre)) producto.Nombre = "Sin nombre";
            }
        }

        #endregion

        public void ReiniciarInventario()
        {
            Productos.Clear();
            IngresosSemana = 0;
        }
    }

    public class InventarioData
    {
        public List<Producto> Productos { get; set; } = new List<Producto>();
        public decimal IngresosSemana { get; set; }
    }
}