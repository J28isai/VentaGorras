namespace UniversityMenuApp.ViewModels;

public class SectionViewModel
{
    public string Title { get; }
    public string Description { get; }

    public SectionViewModel(string title, string description)
    {
        Title = title;
        Description = description;
    }
}
