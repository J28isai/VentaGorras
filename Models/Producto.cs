namespace UniversityMenuApp.Models;

public class Producto
{
    public int IdProducto { get; set; }
    public string Marca { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;

    public double PrecioV    { get; set; }
    public string Foto { get; set; } = string.Empty;

    public Producto(int idpr, string marca, string tipo, string color,double pre ,string foto)
    {
        IdProducto = idpr;
        Marca = marca;
        Tipo = tipo;
        Color = color;
        PrecioV = pre;
        Foto = foto;
    }
}
