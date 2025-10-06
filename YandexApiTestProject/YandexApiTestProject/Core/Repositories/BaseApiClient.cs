using Aquality.Selenium.Core.Logging;
using RestSharp;

namespace YandexApiTestProject.Core.Repositories;

public abstract class BaseApiClient
{
    private readonly RestClient client;
    private const string File = "file";

    protected BaseApiClient()
    {
        var baseUrl = ConfigManager.Instance.GetConfig().SessionSettings.RequestUrl;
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

    protected RestResponse<T> ExecuteFileUpload<T>(string resourceEndPoint, Method method, byte[] file, string fileName)
    {
        Logger.Instance.Debug($"[{GetType().Name} FILE UPLOAD REQUEST] {method} {resourceEndPoint}");
        var request = new RestRequest(resourceEndPoint, method);
        request.AddFile(File, file, fileName);
        var response = client.Execute<T>(request);
        return response;
    }
}