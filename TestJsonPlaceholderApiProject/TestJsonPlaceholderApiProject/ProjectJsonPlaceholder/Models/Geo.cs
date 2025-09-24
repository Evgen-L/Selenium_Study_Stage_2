namespace TestJsonPlaceholderApiProject.ProjectJsonPlaceholder.Models;

public class Geo : IEquatable<Geo>
{
    public string Lat { get; set; }
    public string Lng { get; set; }

    public bool Equals(Geo? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return Lat == other.Lat && Lng == other.Lng;
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((Geo)obj);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Lat, Lng);
    }
}