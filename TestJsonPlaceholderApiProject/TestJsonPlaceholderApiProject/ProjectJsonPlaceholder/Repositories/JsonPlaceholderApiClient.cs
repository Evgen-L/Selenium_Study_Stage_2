using RestSharp;
using TestJsonPlaceholderApiProject.Core.Repositories;
using TestJsonPlaceholderApiProject.Core.Utils;
using TestJsonPlaceholderApiProject.ProjectJsonPlaceholder.Models;

namespace TestJsonPlaceholderApiProject.ProjectJsonPlaceholder.Repositories;

public class JsonPlaceholderApiClient : BaseApiClient
{
    private const string Users = "users";
    private const string Posts = "posts";

    public RestResponse<List<User>> GetUsers()
    {
        return Execute<List<User>>(EndPointsUtility.ConstructEndpoint(Users), Method.Get);
    }

    public RestResponse<User> GetUserWithId(int id)
    {
        return Execute<User>(EndPointsUtility.ConstructEndpoint(Users, id), Method.Get);
    }

    public RestResponse<List<Post>> GetPosts()
    {
        return Execute<List<Post>>(EndPointsUtility.ConstructEndpoint(Posts), Method.Get);
    }

    public RestResponse<Post> GetPostWithId(int id)
    {
        return Execute<Post>(EndPointsUtility.ConstructEndpoint(Posts, id), Method.Get);
    }

    public RestResponse<Post> CreatePost(Post newPost)
    {
        return Execute<Post>(EndPointsUtility.ConstructEndpoint(Posts), Method.Post, newPost);
    }
}