namespace TestJsonPlaceholderApiProject.ProjectJsonPlaceholder.Models;

public class Company
{
    public string Name { get; set; } = string.Empty;
    public string CatchPhrase { get; set; } = string.Empty;
    public string Bs { get; set; } = string.Empty;

    public override bool Equals(object? obj)
    {
        return obj is Company other 
               && Name == other.Name 
               && CatchPhrase == other.CatchPhrase 
               && Bs == other.Bs;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Name, CatchPhrase, Bs);
    }
}