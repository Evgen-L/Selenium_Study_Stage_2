namespace TestJsonPlaceholderApiProject.ProjectJsonPlaceholder.Models;

public class Address : IEquatable<Address>
{
    public string Street { get; set; }
    public string Suite { get; set; }
    public string City { get; set; }
    public string Zipcode { get; set; }
    public Geo Geo { get; set; }

    public bool Equals(Address? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return Street == other.Street && Suite == other.Suite && City == other.City && Zipcode == other.Zipcode && Geo.Equals(other.Geo);
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((Address)obj);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Street, Suite, City, Zipcode, Geo);
    }
}