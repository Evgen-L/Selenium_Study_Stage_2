using RestSharp;
using YandexApiTestProject.Core;
using YandexApiTestProject.Core.Repositories;
using YandexApiTestProject.Core.Utils;
using YandexApiTestProject.ProjectYandexApi.Models;
using YandexApiTestProject.ProjectYandexApi.Models.TestData;

namespace YandexApiTestProject.ProjectYandexApi.Repositories;

public class YandexDiskApiClient : BaseApiClient
{
    private readonly string token;
    
    // Endpoints
    private const string Resources = "resources";
    private const string Trash = "trash";
    private const string Upload = "upload";
    private const string Download = "download";
    private const string Restore = "restore";
    
    // Parameters
    private const string PathParam = "path";
    private const string OverwriteParam = "overwrite";
    private const string NameParam = "name";
    
    // Headers
    private const string AuthorizationHeader = "Authorization";
    private const string ContentTypeHeader = "Content-Type";
    private const string OAuthPrefix = "OAuth";

    public YandexDiskApiClient()
    {
        var testData = TestDataManager<TestData>.GetTestData(ConfigManager.Instance.GetConfig().TestDataPath.FileName);
        token = testData.AppData.Token;
    }

    public RestResponse<UploadUrlResponse> GetUploadUrl(string filePath, bool? overwrite = true)
    {
        var request = new RestRequest(EndPointsUtility.ConstructEndpoint(Resources, Upload));
        request.AddQueryParameter(PathParam, filePath);
        request.AddQueryParameter(OverwriteParam, overwrite?.ToString() ?? true.ToString());
        request.AddHeader(AuthorizationHeader, $"{OAuthPrefix} {token}");
        
        return Execute<UploadUrlResponse>(request);
    }

    public RestResponse UploadFile(string uploadUrl, byte[] fileContent, string contentType)
    {
        var client = new RestClient();
        var request = new RestRequest(uploadUrl, Method.Put);
        request.AddHeader(ContentTypeHeader, contentType);
        request.AddParameter(contentType, fileContent, ParameterType.RequestBody);
        
        return client.Execute(request);
    }

    public RestResponse DeleteFile(string path, bool permanently = false)
    {
        var endpoint = permanently ? Resources : EndPointsUtility.ConstructEndpoint(Trash, Resources);
        var request = new RestRequest(endpoint, Method.Delete);
        request.AddQueryParameter(PathParam, path);
        request.AddHeader(AuthorizationHeader, $"{OAuthPrefix} {token}");
        
        return Execute<dynamic>(request);
    }

    public RestResponse RestoreFile(string path, string newName, bool overwrite = false)
    {
        var request = new RestRequest(EndPointsUtility.ConstructEndpoint(Trash, Resources, Restore), Method.Put);
        request.AddQueryParameter(PathParam, path);
        request.AddQueryParameter(NameParam, newName);
        request.AddQueryParameter(OverwriteParam, overwrite.ToString());
        request.AddHeader(AuthorizationHeader, $"{OAuthPrefix} {token}");
        
        return Execute<dynamic>(request);
    }

    public RestResponse<FileInfoResponse> GetFileInfo(string path)
    {
        var request = new RestRequest(Resources);
        request.AddQueryParameter(PathParam, path);
        request.AddHeader(AuthorizationHeader, $"{OAuthPrefix} {token}");
        
        return Execute<FileInfoResponse>(request);
    }

    public RestResponse DownloadFile(string filePath)
    {
        var downloadRequest = new RestRequest(EndPointsUtility.ConstructEndpoint(Resources, Download));
        downloadRequest.AddQueryParameter(PathParam, filePath);
        downloadRequest.AddHeader(AuthorizationHeader, $"{OAuthPrefix} {token}");
        var downloadUrlResponse = Execute<DownloadUrlResponse>(downloadRequest);
        
        if (!downloadUrlResponse.IsSuccessful)
            return downloadUrlResponse;

        var client = new RestClient();
        return client.Execute(new RestRequest(downloadUrlResponse.Data.Href));
    }
}