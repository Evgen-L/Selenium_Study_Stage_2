using Aquality.Selenium.Core.Logging;
using RestSharp;
using TestJsonPlaceholderApiProject.Core;

namespace TestJsonPlaceholderApiProject.ProjectJsonPlaceholder.Repositories;

public abstract class BaseApiClient
{
    private readonly RestClient client;

    protected BaseApiClient()
    {
        var baseUrl = ConfigManager.Instance.GetConfig().SessionSettings.HomeUrl;
        Logger.Instance.Debug($"[{GetType().Name} INIT] Base URL: {baseUrl}");
        client = new RestClient(baseUrl);
    }

    protected RestResponse<T> Execute<T>(string resourceEndPoint, Method method, object body = null)
    {
        Logger.Instance.Debug($"[{GetType().Name} REQUEST] {method} {resourceEndPoint} {body}");
        var request = new RestRequest(resourceEndPoint, method);

        if (body != null)
        {
            request.AddJsonBody(body);
        }

        var response = client.Execute<T>(request);
        return response;
    }
}