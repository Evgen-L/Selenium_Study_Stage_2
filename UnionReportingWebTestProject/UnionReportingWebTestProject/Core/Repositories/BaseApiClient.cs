using Aquality.Selenium.Core.Logging;
using RestSharp;
using UnionReportingWebTestProject.ProjectUnionReportingWeb.Configs;

namespace UnionReportingWebTestProject.Core.Repositories;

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
    
    protected RestResponse Execute(RestRequest request)
    {
        Logger.Instance.Debug($"[{GetType().Name} REQUEST] {request.Method} {request.Resource}");
        return client.Execute(request);
    }
}