using Aquality.Selenium.Core.Logging;
using RestSharp;

namespace YandexApiTestProject.Core.Repositories;

public abstract class BaseApiClient
{
    private readonly RestClient client;

    protected BaseApiClient()
    {
        var baseUrl = ConfigManager.Instance.GetConfig().SessionSettings.RequestUrl;
        Logger.Instance.Debug($"[{GetType().Name} INIT] Base URL: {baseUrl}");
        client = new RestClient(baseUrl);
    }
    
    protected RestResponse<T> Execute<T>(RestRequest request)
    {
        Logger.Instance.Debug($"[{GetType().Name} REQUEST] {request.Method} {request.Resource}");
        return client.Execute<T>(request);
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