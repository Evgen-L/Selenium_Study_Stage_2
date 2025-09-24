namespace TestJsonPlaceholderApiProject.ProjectJsonPlaceholder.Models.TestData;

public class PostData
{
    public List<Post> Posts { get; set; } = new();
    
    public int SpecificPostId { get; set; } 
    public int SpecificNonExistentPostId { get; set; }
    public int PostTitleLength { get; set; }
    public int PostBodyLength { get; set; }
    public int MaxUserId { get; set; }
    public int SpecificUserId { get; set; }

    public Post? GetPostWithId(int postId)
    {
        return Posts.Find(post => post.Id == postId);
    }
}