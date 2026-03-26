namespace UniversityMenuApp.Models;

public class Cliente
{
    public int IdCliente { get; set; }
    public string NombreCli { get; set; } = string.Empty;

    public Cliente(int Icl, string Ncl)
    {
        IdCliente = Icl;
        NombreCli = Ncl;
    }
}
