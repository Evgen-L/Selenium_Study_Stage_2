namespace TestJsonPlaceholderApiProject.ProjectJsonPlaceholder.Models;

public class Address
{
    public string Street { get; set; } = string.Empty;
    public string Suite { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Zipcode { get; set; } = string.Empty;
    public Geo Geo { get; set; } = new();

    public override bool Equals(object? obj)
    {
        return obj is Address other 
               && Street == other.Street 
               && Suite == other.Suite 
               && City == other.City 
               && Zipcode == other.Zipcode 
               && Geo.Equals(other.Geo);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Street, Suite, City, Zipcode, Geo);
    }
}