namespace TestJsonPlaceholderApiProject.ProjectJsonPlaceholder.Models;

public class User : IEquatable<User>
{
    public int? Id { get; set; }
    public string Name { get; set; }
    public string Username { get; set; }
    public string Email { get; set; }
    public Address Address { get; set; }
    public string Phone { get; set; }
    public string Website { get; set; }
    public Company Company { get; set; }

    public bool Equals(User? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return Id == other.Id && Name == other.Name && Username == other.Username && Email == other.Email && Address.Equals(other.Address) && Phone == other.Phone && Website == other.Website && Company.Equals(other.Company);
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((User)obj);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Id, Name, Username, Email, Address, Phone, Website, Company);
    }
}