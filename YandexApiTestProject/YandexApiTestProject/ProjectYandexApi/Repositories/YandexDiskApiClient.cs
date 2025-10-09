using System.Net;
using RestSharp;
using YandexApiTestProject.Core;
using YandexApiTestProject.Core.Data;
using YandexApiTestProject.Core.Repositories;
using YandexApiTestProject.Core.Utils;
using YandexApiTestProject.ProjectYandexApi.Data;
using YandexApiTestProject.ProjectYandexApi.Models;
using YandexApiTestProject.ProjectYandexApi.Models.TestData;

namespace YandexApiTestProject.ProjectYandexApi.Repositories;

public class YandexDiskApiClient : BaseApiClient
{
    private readonly string token;

    public YandexDiskApiClient()
    {
        var testData = TestDataManager<TestData>.GetTestData(ConfigManager.Instance.GetConfig().TestDataPath.FileName);
        token = testData.AppData.Token;
    }

    public RestResponse<UploadUrlResponse> GetUploadUrl(string filePath, bool? overwrite = true)
    {
        var request = new RestRequest(EndPointsUtility.ConstructEndpoint(YandexDiskApiHttpConsts.Resources, YandexDiskApiHttpConsts.Upload));
        request.AddQueryParameter(YandexDiskApiHttpConsts.PathParam, filePath);
        request.AddQueryParameter(YandexDiskApiHttpConsts.OverwriteParam, overwrite?.ToString() ?? true.ToString());
        request.AddHeader(HttpRequestHeader.Authorization.ToString(), $"{HttpConstants.OAuthPrefix} {token}");
        
        return Execute<UploadUrlResponse>(request);
    }

    public RestResponse UploadFile(string uploadUrl, byte[] fileContent, string contentType)
    {
        var client = new RestClient();
        var request = new RestRequest(uploadUrl, Method.Put);
        request.AddHeader(HttpConstants.ContentTypeHeader, contentType);
        request.AddParameter(contentType, fileContent, ParameterType.RequestBody);
        
        return client.Execute(request);
    }

    public RestResponse DeleteFile(string path, bool permanently = false)
    {
        var request = new RestRequest(YandexDiskApiHttpConsts.Resources, Method.Delete);
        request.AddQueryParameter(YandexDiskApiHttpConsts.PathParam, path);
        request.AddQueryParameter(YandexDiskApiHttpConsts.PermanentlyParam, permanently);
        request.AddHeader(HttpRequestHeader.Authorization.ToString(), $"{HttpConstants.OAuthPrefix} {token}");
        
        return Execute<dynamic>(request);
    }

    public RestResponse RestoreFile(string path, string newName, bool overwrite = false)
    {
        var request = new RestRequest(EndPointsUtility.ConstructEndpoint(YandexDiskApiHttpConsts.Trash, YandexDiskApiHttpConsts.Resources, YandexDiskApiHttpConsts.Restore), Method.Put);
        request.AddQueryParameter(YandexDiskApiHttpConsts.PathParam, path);
        request.AddQueryParameter(YandexDiskApiHttpConsts.NameParam, newName);
        request.AddQueryParameter(YandexDiskApiHttpConsts.OverwriteParam, overwrite.ToString());
        request.AddHeader(HttpRequestHeader.Authorization.ToString(), $"{HttpConstants.OAuthPrefix} {token}");
        
        return Execute<object>(request);
    }
    
    public RestResponse<TrashItemsInfoResponse> GetTrashItemsInfo()
    {
        var request = new RestRequest(EndPointsUtility.ConstructEndpoint(YandexDiskApiHttpConsts.Trash, YandexDiskApiHttpConsts.Resources));
        request.AddHeader(HttpRequestHeader.Authorization.ToString(), $"{HttpConstants.OAuthPrefix} {token}");
        return Execute<TrashItemsInfoResponse>(request);
    }

    public RestResponse<DownloadUrlResponse> GetDownloadUrl(string filePath)
    {
        var request = new RestRequest(EndPointsUtility.ConstructEndpoint(YandexDiskApiHttpConsts.Resources, YandexDiskApiHttpConsts.Download));
        request.AddQueryParameter(YandexDiskApiHttpConsts.PathParam, filePath);
        request.AddHeader(HttpRequestHeader.Authorization.ToString(), $"{HttpConstants.OAuthPrefix} {token}");
        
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
        
        var request = new RestRequest(EndPointsUtility.ConstructEndpoint(YandexDiskApiHttpConsts.Resources, YandexDiskApiHttpConsts.Move), Method.Post);
        request.AddQueryParameter(YandexDiskApiHttpConsts.FromParam, filePath);
        request.AddQueryParameter(YandexDiskApiHttpConsts.PathParam, newFilePath);
        request.AddQueryParameter(YandexDiskApiHttpConsts.OverwriteParam, overwrite.ToString().ToLower());
        request.AddHeader(HttpRequestHeader.Authorization.ToString(), $"{HttpConstants.OAuthPrefix} {token}");

        var response = Execute<dynamic>(request);
        
        return response;
    }
}