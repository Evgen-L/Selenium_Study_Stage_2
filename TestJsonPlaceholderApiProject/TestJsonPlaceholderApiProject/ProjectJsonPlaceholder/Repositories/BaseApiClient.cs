using RestSharp;
using TestJsonPlaceholderApiProject.Core;

namespace TestJsonPlaceholderApiProject.ProjectJsonPlaceholder.Repositories;

public abstract class BaseApiClient
{
    private readonly RestClient client;

    protected BaseApiClient()
    {
        client = new RestClient(ConfigManager.Instance.GetConfig().SessionSettings.HomeUrl);
    }

    protected RestResponse<T> Execute<T>(string resourceEndPoint, Method method, object body = null)
    {
        var request = new RestRequest(resourceEndPoint, method);

        if (body != null)
        {
            request.AddJsonBody(body);
        }

        var response = client.Execute<T>(request);
        return response;
    }
}