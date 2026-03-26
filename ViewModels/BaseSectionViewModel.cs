namespace UniversityMenuApp.ViewModels;

public class BaseSectionViewModel
{
    public string Titulo { get; }
    public string Descripcion { get; }

    public BaseSectionViewModel(string titulo, string descripcion)
    {
        Titulo = titulo;
        Descripcion = descripcion;
    }
}
