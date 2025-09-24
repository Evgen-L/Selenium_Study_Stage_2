namespace TestJsonPlaceholderApiProject.ProjectJsonPlaceholder.Models;

public class Company : IEquatable<Company>
{
    public string Name { get; set; }
    public string CatchPhrase { get; set; }
    public string Bs { get; set; }

    public bool Equals(Company? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return Name == other.Name && CatchPhrase == other.CatchPhrase && Bs == other.Bs;
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((Company)obj);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Name, CatchPhrase, Bs);
    }
}