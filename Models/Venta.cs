namespace UniversityMenuApp.Models;

public class Venta
{
    public int IdVenta { get; set; }
    public string Descripcion { get; set; } = string.Empty;

    public Venta(int Iv, string Desc)
    {
       IdVenta = Iv;
       Descripcion = Desc;
    }
}
