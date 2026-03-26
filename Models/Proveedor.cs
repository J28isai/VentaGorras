using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VentaGorras.Models
{
    public class Proveedor
    {
        public int IdProveedor { get; set; }
        public string NombrePv { get; set; } = string.Empty;

        public Proveedor(int IdPv, string Npv)
        {
           IdProveedor = IdPv;
            NombrePv = Npv;
        }
    }
}
