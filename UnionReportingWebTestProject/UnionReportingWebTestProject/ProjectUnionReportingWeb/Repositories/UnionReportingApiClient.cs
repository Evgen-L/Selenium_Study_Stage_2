using RestSharp;
using UnionReportingWebTestProject.Core.Repositories;
using UnionReportingWebTestProject.Core.Utils;
using UnionReportingWebTestProject.ProjectUnionReportingWeb.Models;

namespace UnionReportingWebTestProject.ProjectUnionReportingWeb.Repositories;

public class UnionReportingApiClient : BaseApiClient
{
    private const string Token = "Token";
    private const string Get = "Get";
    private const string Put = "put";
    private const string Test = "test";
    private const string Json = "json";
    private const string Update = "update";
    private const string Log = "log";
    private const string Attachment = "attachment";

    private const string VariantParam = "variant";
    private const string ProjectIdParam = "projectId";
    private const string SidParam = "SID";
    private const string ProjectnameParam = "projectName";
    private const string TestNameParam = "testName";
    private const string MethodNameParam = "methodName";
    private const string EnvParam = "env";
    private const string StartTimeParam = "startTime";
    private const string BrowserParam = "browser";
    private const string TestIdParam = "testId";
    private const string StatusParam = "status";
    private const string EndTimeParam = "endTime";
    private const string ContentParam = "content";
    private const string IsExceptionParam = "isException";
    private const string ContentTypeParam = "contentType";


    public RestResponse<TokenResponse> GenerateVariantToken(int variant)
    {
        var request = new RestRequest(EndPointsUtility.ConstructEndpoint(Token, Get), Method.Post);

        request.AddParameter(VariantParam, variant);

        return Execute<TokenResponse>(request);
    }

    public RestResponse<List<TestResponse>> GetProjectTests(int projectId)
    {
        var request = new RestRequest(EndPointsUtility.ConstructEndpoint(Test, Get, Json), Method.Post);

        request.AddParameter(ProjectIdParam, projectId);

        return Execute<List<TestResponse>>(request);
    }

    /// <summary>
    /// По идее потом можно будет избавиться от параметров используя аттрибуты описания
    /// Еще вот думаю нужно ли под id писать response-класс
    /// И интересно а прокатит ли добавление через AddJsonBody, а не через добавление параметров, как указано в апихе
    /// </summary>
    /// <param name="createTest"></param>
    /// <returns></returns>
    public RestResponse<int> AddTestToProject(CreateTestRequest createTest)
    {
        var request = new RestRequest(EndPointsUtility.ConstructEndpoint(Test, Put), Method.Post);

        request.AddParameter(SidParam, createTest.SID);
        request.AddParameter(ProjectnameParam, createTest.ProjectName);
        request.AddParameter(TestNameParam, createTest.TestName);
        request.AddParameter(MethodNameParam, createTest.MethodName);
        request.AddParameter(EnvParam, createTest.Environment);
        if (createTest.StartTime is not null)
        {
            request.AddParameter(StartTimeParam, createTest.StartTime);
        }

        if (createTest.Browser is not null)
        {
            request.AddParameter(BrowserParam, createTest.Browser);
        }

        return Execute<int>(request);
    }

    public RestResponse UpdateTestStatus(UpdateTestStatusRequest updateRequest)
    {
        var request = new RestRequest(EndPointsUtility.ConstructEndpoint(Test, Update), Method.Post);

        request.AddParameter(TestIdParam, updateRequest.TestId);
        request.AddParameter(StatusParam, updateRequest.Status);

        if (!string.IsNullOrEmpty(updateRequest.EndTime))
        {
            request.AddParameter(EndTimeParam, updateRequest.EndTime);
        }

        return Execute(request);
    }

    public RestResponse AddTestLog(AddTestLogRequest logRequest)
    {
        var request = new RestRequest(EndPointsUtility.ConstructEndpoint(Test, Put, Log), Method.Post);

        request.AddParameter(TestIdParam, logRequest.TestId);
        request.AddParameter(ContentParam, logRequest.Content);
        request.AddParameter(IsExceptionParam, logRequest.IsException.ToString().ToLower());

        return Execute(request);
    }

    public RestResponse AddTestAttachment(AddTestAttachmentRequest attachmentRequest)
    {
        var request = new RestRequest(EndPointsUtility.ConstructEndpoint(Test, Put, Attachment), Method.Post);

        request.AddParameter(TestIdParam, attachmentRequest.TestId);

        var body = new
        {
            content = Convert.ToBase64String(attachmentRequest.Content),
            contentType = attachmentRequest.ContentType
        };

        request.AddJsonBody(body);

        return Execute(request);
    }
}