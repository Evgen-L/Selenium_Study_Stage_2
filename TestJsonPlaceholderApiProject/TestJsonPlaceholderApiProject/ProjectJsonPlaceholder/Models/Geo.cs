namespace TestJsonPlaceholderApiProject.ProjectJsonPlaceholder.Models;

public class Geo
{
    public string Lat { get; set; } = string.Empty;
    public string Lng { get; set; } = string.Empty;

    public override bool Equals(object? obj)
    {
        return obj is Geo other 
               && Lat == other.Lat 
               && Lng == other.Lng;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Lat, Lng);
    }
}