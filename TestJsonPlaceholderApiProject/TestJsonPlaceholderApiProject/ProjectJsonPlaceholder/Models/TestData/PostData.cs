namespace TestJsonPlaceholderApiProject.ProjectJsonPlaceholder.Models.TestData;

public class PostData
{
    public required List<Post> Posts { get; set; }
    public int SpecificPostId { get; set; } 
    public int SpecificNonExistentPostId { get; set; }
    public int PostTitleLength { get; set; }
    public int PostBodyLength { get; set; }
    public int MaxUserId { get; set; }
    public int SpecificUserId { get; set; }
}