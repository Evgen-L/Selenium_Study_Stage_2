using System.Net;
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
    
    private const string Resources = "resources";
    private const string Trash = "trash";
    private const string Upload = "upload";
    private const string Download = "download";
    private const string Restore = "restore";
    private const string Move = "move";
    
    private const string PathParam = "path";
    private const string OverwriteParam = "overwrite";
    private const string NameParam = "name";
    private const string FromParam = "from";
    private const string PermanentlyParam = "permanently";
    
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
        request.AddHeader(HttpRequestHeader.Authorization.ToString(), $"{OAuthPrefix} {token}");
        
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
        var request = new RestRequest(Resources, Method.Delete);
        request.AddQueryParameter(PathParam, path);
        request.AddQueryParameter(PermanentlyParam, permanently);
        request.AddHeader(HttpRequestHeader.Authorization.ToString(), $"{OAuthPrefix} {token}");
        
        return Execute<dynamic>(request);
    }

    public RestResponse RestoreFile(string path, string newName, bool overwrite = false)
    {
        var request = new RestRequest(EndPointsUtility.ConstructEndpoint(Trash, Resources, Restore), Method.Put);
        request.AddQueryParameter(PathParam, path);
        request.AddQueryParameter(NameParam, newName);
        request.AddQueryParameter(OverwriteParam, overwrite.ToString());
        request.AddHeader(HttpRequestHeader.Authorization.ToString(), $"{OAuthPrefix} {token}");
        
        return Execute<dynamic>(request);
    }
    
    public RestResponse<TrashItemsInfoResponse> GetTrashItemsInfo()
    {
        var request = new RestRequest(EndPointsUtility.ConstructEndpoint(Trash, Resources));
        request.AddHeader(HttpRequestHeader.Authorization.ToString(), $"{OAuthPrefix} {token}");
        return Execute<TrashItemsInfoResponse>(request);
    }

    public RestResponse<DownloadUrlResponse> GetDownloadUrl(string filePath)
    {
        var request = new RestRequest(EndPointsUtility.ConstructEndpoint(Resources, Download));
        request.AddQueryParameter(PathParam, filePath);
        request.AddHeader(HttpRequestHeader.Authorization.ToString(), $"{OAuthPrefix} {token}");
        
        return Execute<DownloadUrlResponse>(request);
    }

    public RestResponse DownloadFile(string downloadUrl)
    {
        var client = new RestClient();
        return client.Execute(new RestRequest(downloadUrl));
    }
    
    public RestResponse ChangeFileExtension(string filePath, string newExtension, bool overwrite = true)
    {
        var newFilePath = Path.ChangeExtension(filePath, newExtension);
        
        var request = new RestRequest(EndPointsUtility.ConstructEndpoint(Resources, Move), Method.Post);
        request.AddQueryParameter(FromParam, filePath);
        request.AddQueryParameter(PathParam, newFilePath);
        request.AddQueryParameter(OverwriteParam, overwrite.ToString().ToLower());
        request.AddHeader(HttpRequestHeader.Authorization.ToString(), $"{OAuthPrefix} {token}");

        var response = Execute<dynamic>(request);
        
        return response;
    }
}