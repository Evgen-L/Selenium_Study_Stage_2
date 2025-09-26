using TestJsonPlaceholderApiProject.ProjectJsonPlaceholder.Repositories;

namespace TestDbJournalProject;

public class Tests
{
    [SetUp]
    public void Setup()
    {
    }

    [Test]
    public void Test1()
    {
        var client = new JsonPlaceholderApiClient();
        var restResponse = client.GetPosts();
        restResponse.Data.ToString();
        Assert.Pass();
    }
}