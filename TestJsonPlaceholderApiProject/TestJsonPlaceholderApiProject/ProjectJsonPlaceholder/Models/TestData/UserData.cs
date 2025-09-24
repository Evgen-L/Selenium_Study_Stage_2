namespace TestJsonPlaceholderApiProject.ProjectJsonPlaceholder.Models.TestData;

public class UserData
{
    public List<User> Users { get; set; } = new();
    public int SpecificUserId { get; set; }
    
    public User? GetUserWithId(int userId)
    {
        return Users.Find(user => user.Id == userId);
    }
}