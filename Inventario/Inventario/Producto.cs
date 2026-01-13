using System;

namespace Inventario
{
    public class Producto
    {
        private int _cantidad;
        private int _unidadesVendidas;
        private decimal _precioUnitario;

        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public int Cantidad
        {
            get => _cantidad;
            set => _cantidad = value < 0 ? 0 : value;
        }

        public decimal PrecioUnitario
        {
            get => _precioUnitario;
            set => _precioUnitario = value < 0 ? 0 : value;
        }

        public int UnidadesVendidas
        {
            get => _unidadesVendidas;
            set => _unidadesVendidas = value < 0 ? 0 : value;
        }

        public decimal ValorTotalStock => Cantidad * PrecioUnitario;

        public decimal ValorTotalVendido => UnidadesVendidas * PrecioUnitario;

        public bool EstaDisponible => Cantidad > 0;

        public bool EstaAgotado => Cantidad == 0;

        public Producto() { }

        public Producto(int id, string nombre, int cantidad, decimal precioUnitario)
        {
            Id = id;
            Nombre = nombre ?? string.Empty;
            Cantidad = cantidad;
            PrecioUnitario = precioUnitario;
            UnidadesVendidas = 0;
        }

        public decimal RegistrarVenta(int cantidad)
        {
            if (cantidad <= 0)
                throw new ArgumentException("La cantidad debe ser mayor a cero.", nameof(cantidad));

            if (cantidad > Cantidad)
                throw new InvalidOperationException($"Stock insuficiente. Disponible: {Cantidad}, solicitado: {cantidad}");

            Cantidad -= cantidad;
            UnidadesVendidas += cantidad;
            return cantidad * PrecioUnitario;
        }

        public void AgregarStock(int cantidad)
        {
            if (cantidad <= 0)
                throw new ArgumentException("La cantidad debe ser mayor a cero.", nameof(cantidad));

            Cantidad += cantidad;
        }

        public void ReiniciarVentas()
        {
            UnidadesVendidas = 0;
        }

        public override string ToString()
        {
            return $"[{Id}] {Nombre} - Stock: {Cantidad}, Precio: ${PrecioUnitario:N0}";
        }

        public override bool Equals(object obj)
        {
            return obj is Producto producto && Id == producto.Id;
        }

        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }
    }
}