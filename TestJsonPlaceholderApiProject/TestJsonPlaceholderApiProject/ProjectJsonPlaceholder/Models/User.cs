namespace TestJsonPlaceholderApiProject.ProjectJsonPlaceholder.Models;

public class User
{
    public int? Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public Address Address { get; set; } = new();
    public string Phone { get; set; } = string.Empty;
    public string Website { get; set; } = string.Empty;
    public Company Company { get; set; } = new();

    public override bool Equals(object? obj)
    {
        return obj is User other 
               && Id == other.Id
               && Name == other.Name
               && Username == other.Username
               && Email == other.Email
               && Address.Equals(other.Address)
               && Phone == other.Phone
               && Website == other.Website
               && Company.Equals(other.Company);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Id, Name, Username, Email, Address, Phone, Website, Company);
    }
}