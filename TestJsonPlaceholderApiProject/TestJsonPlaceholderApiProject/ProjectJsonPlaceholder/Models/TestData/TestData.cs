namespace TestJsonPlaceholderApiProject.ProjectJsonPlaceholder.Models.TestData;

public class TestData
{
    public List<Post> Posts { get; set; } = new();

    public Post? GetPostWithId(int postId)
    {
        return Posts.Find(post => post.Id == postId);
    }
}