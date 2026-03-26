using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VentaGorras.Models
{
    public class Inventario
    {
        public int IdCompra { get; set; }
        public int IdProducto { get; set; }
        public string Marca { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public int Cantidad { get; set; }
        public double Cost { get; set; }
        public double PrecioV { get; set; }
        public int IdProveedor { get; set; }

        public Inventario(int idCompra, int idProducto, string marca, string tipo, string color, int cantidad, double cost, double precioV, int idProveedor)
        {
            IdCompra = idCompra;
            IdProducto = idProducto;
            Marca = marca;
            Tipo = tipo;
            Color = color;
            Cantidad = cantidad;
            Cost = cost;
            PrecioV = precioV;
            IdProveedor = idProveedor;
        }

    }
}
