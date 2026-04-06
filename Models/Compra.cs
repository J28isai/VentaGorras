namespace UniversityMenuApp.Models;

public class Compra
{
    public int IdCompra { get; set; }

    public int IdProducto { get; set; }
    public int IdProveedor { get; set; }

    public string Descripcion { get; set; } = string.Empty;
    public int Cantidad { get; set; }

    public double Cost { get; set; }

    public Compra(int Icpr, int idpr, int idpv, string decpr, int cant, double cost)
    {
        IdCompra = Icpr;
        IdProducto = idpr;
        IdProveedor = idpv;
        Descripcion = decpr;
        Cantidad = cant;
        Cost = cost;

    }
}
