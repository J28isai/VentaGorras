namespace UniversityMenuApp.Models;

public class Producto
{
    public int IdProducto { get; set; }
    public string Marca { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public string Foto { get; set; } = string.Empty;

    public Producto(int idpr, string marca, string tipo, string color, string foto)
    {
        IdProducto = idpr;
        Marca = marca;
        Tipo = tipo;
        Color = color;
        Foto = foto;
    }
}
