namespace UniversityMenuApp.Models;

public class Compra
{
    public int IdCompra { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public string NombreCpr { get; set; } = string.Empty;
    public int Cantidad { get; set; }

    public double Cost { get; set; }
    
    public Compra(int Icpr, string decpr, string Ncpr, int cant, double cost)
    {
        IdCompra = Icpr;
        Descripcion = decpr;        
        NombreCpr = Ncpr;
        Cantidad = cant;
        Cost = cost;
        
    }
}
