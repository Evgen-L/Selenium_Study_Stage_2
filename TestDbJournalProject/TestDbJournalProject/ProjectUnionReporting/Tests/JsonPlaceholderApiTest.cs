using System.Net;
using System.Net.Mime;
using Aquality.Selenium.Core.Logging;
using TestDbJournalProject.Core;
using TestDbJournalProject.Core.Tests;
using TestJsonPlaceholderApiProject.Core;
using TestJsonPlaceholderApiProject.Core.Utils;
using TestJsonPlaceholderApiProject.ProjectJsonPlaceholder;
using TestJsonPlaceholderApiProject.ProjectJsonPlaceholder.Models;
using TestJsonPlaceholderApiProject.ProjectJsonPlaceholder.Models.TestData;
using TestJsonPlaceholderApiProject.ProjectJsonPlaceholder.Repositories;

namespace TestDbJournalProject.ProjectUnionReporting.Tests;

public class JsonPlaceholderApiTest : BaseTest
{
    [Test]
    public void ApiWorksCorrectly()
    {
        var client = new JsonPlaceholderApiClient();
        var testData = TestDataManager<TestData>.GetTestData(ConfigManager.Instance.GetConfig().TestDataPath.JsonPlaceholderFileName);
        
        Logger.Instance.Info("Step 1: Getting sorted posts");
        var postsResponse =  client.GetPosts();
        Assert.That(postsResponse, Is.Not.Null, "No posts returned");
        Assert.Multiple(() =>
        {
            Assert.That(postsResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK), "Status code is not 200");
            Assert.That(postsResponse.ContentType, Is.EqualTo(MediaTypeNames.Application.Json), "Content type is not json");
        });

        var posts = postsResponse.Data;
        Assert.That(posts, Is.Not.Null.And.Not.Empty, "No posts returned");
        Assert.That(posts, Is.Ordered.Ascending.By(nameof(Post.Id)), "Post list is not sortered by id");
        
        Logger.Instance.Info($"Step 2: Getting post with id: {testData.PostData.SpecificPostId}");
        var expectedPost = testData.PostData.Posts.FirstOrDefault(post => post.Id == testData.PostData.SpecificPostId);
        Assert.That(expectedPost, Is.Not.Null, $"Missing expected post data for checking with id: {testData.PostData.SpecificPostId}");
        
        var postResponse = client.GetPostWithId(testData.PostData.SpecificPostId);
        Assert.That(postResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK), "Status code is not 200");
        
        var realPost = postResponse.Data;
        Assert.Multiple(() =>
        {
            Assert.That(realPost.Id, Is.EqualTo(testData.PostData.SpecificPostId), "Expected post to the same id");
            Assert.That(realPost.UserId, Is.EqualTo(expectedPost.UserId), "Expected post to be the same user id");
            Assert.That(realPost.Title, Is.Not.Empty, "Post title is empty");
            Assert.That(realPost.Body, Is.Not.Empty, "Post body is empty");
        });
        
        Logger.Instance.Info($"Step 3: Getting non-existent post with id: {testData.PostData.SpecificNonExistentPostId}");
        var nonExistentPostResponse = client.GetPostWithId(testData.PostData.SpecificNonExistentPostId);
        Assert.Multiple(() =>
        {
            Assert.That(nonExistentPostResponse.StatusCode, Is.EqualTo(HttpStatusCode.NotFound), "Status code is not 404");
            Assert.That(nonExistentPostResponse.Content?.Trim(), Is.EqualTo(testData.JsonResponseDefaults.EmptyBodySymbol), "Response body is not empty");
        });
        
        Logger.Instance.Info($"Step 4: Post request to create new post with UserId: {testData.PostData.SpecificUserId}");
        var newPost = RandomUtility.GeneratePost(testData.PostData.PostTitleLength, testData.PostData.PostBodyLength, testData.PostData.MaxUserId);
        newPost.UserId = testData.PostData.SpecificUserId;
        var createPostResponse = client.CreatePost(newPost);
        Assert.That(createPostResponse.StatusCode, Is.EqualTo(HttpStatusCode.Created), "Status code is not 201");
        
        var createdPost = createPostResponse.Data;
        Assert.Multiple(() =>
        {
            Assert.That(createdPost.Title, Is.EqualTo(newPost.Title), "Post title is not the same");
            Assert.That(createdPost.Body, Is.EqualTo(newPost.Body), "Post body is not the same");
            Assert.That(createdPost.UserId, Is.EqualTo(newPost.UserId), "Expected post to be the same user id");
            Assert.That(createdPost.Id.HasValue, Is.True, "Missing Id in body");
        });
        
        Logger.Instance.Info("Step 5: Getting users");
        var usersResponse = client.GetUsers();
        Assert.Multiple(() =>
        {
            Assert.That(usersResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK), "Status code is not 200");
            Assert.That(usersResponse.ContentType, Is.EqualTo(MediaTypeNames.Application.Json), "Content type is not json");
        });

        var users = usersResponse.Data;
        Assert.That(users, Is.Not.Null.And.Not.Empty);

        var expectedUser = testData.UserData.Users.FirstOrDefault(user => user.Id == testData.UserData.SpecificUserId);
        var realUserFromList = users.FirstOrDefault(user => user.Id == testData.UserData.SpecificUserId);
        Assert.Multiple(() =>
        {
            Assert.That(expectedUser, Is.Not.Null, $"Missing expected user data for checking with id: {testData.UserData.SpecificUserId}");
            Assert.That(realUserFromList, Is.Not.Null, $"Missing requested user data for id: {testData.UserData.SpecificUserId}");
            Assert.That(realUserFromList, Is.EqualTo(expectedUser), "Received user data does not match expected data");
        });

        Logger.Instance.Info($"Step 6: Getting user with id: {testData.UserData.SpecificUserId}");
        var userResponse = client.GetUserWithId(testData.UserData.SpecificUserId);
        Assert.That(userResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK), "Status code is not 200");
        
        var realUser = userResponse.Data;
        Assert.That(realUser, Is.EqualTo(expectedUser), "Received user does not match expected user");
    }
}