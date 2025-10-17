using RestSharp;
using UnionReportingWebTestProject.Core.Repositories;
using UnionReportingWebTestProject.Core.Utils;
using UnionReportingWebTestProject.ProjectUnionReportingWeb.Data;
using UnionReportingWebTestProject.ProjectUnionReportingWeb.Models;

namespace UnionReportingWebTestProject.ProjectUnionReportingWeb.Repositories;

public class UnionReportingApiClient : BaseApiClient
{
    public RestResponse<string> GenerateVariantToken(int variant)
    {
        var request = new RestRequest(EndPointsUtility.ConstructEndpoint(UnionReportingApiHttpConsts.Token, UnionReportingApiHttpConsts.Get), Method.Post);

        request.AddParameter(UnionReportingApiHttpConsts.VariantParam, variant);

        return Execute<string>(request);
    }

    public RestResponse<List<TestResponse>> GetProjectTests(int projectId)
    {
        var request = new RestRequest(EndPointsUtility.ConstructEndpoint(UnionReportingApiHttpConsts.Test, UnionReportingApiHttpConsts.Get, UnionReportingApiHttpConsts.Json), Method.Post);

        request.AddParameter(UnionReportingApiHttpConsts.ProjectIdParam, projectId);

        return Execute<List<TestResponse>>(request);
    }
    
    public RestResponse<int> AddTestToProject(CreateTestRequest createTest)
    {
        var request = new RestRequest(EndPointsUtility.ConstructEndpoint(UnionReportingApiHttpConsts.Test, UnionReportingApiHttpConsts.Put), Method.Post);

        request.AddParameter(UnionReportingApiHttpConsts.SidParam, createTest.SID);
        request.AddParameter(UnionReportingApiHttpConsts.ProjectnameParam, createTest.ProjectName);
        request.AddParameter(UnionReportingApiHttpConsts.TestNameParam, createTest.TestName);
        request.AddParameter(UnionReportingApiHttpConsts.MethodNameParam, createTest.MethodName);
        request.AddParameter(UnionReportingApiHttpConsts.EnvParam, createTest.Environment);
        if (createTest.StartTime is not null)
        {
            request.AddParameter(UnionReportingApiHttpConsts.StartTimeParam, createTest.StartTime);
        }

        if (createTest.Browser is not null)
        {
            request.AddParameter(UnionReportingApiHttpConsts.BrowserParam, createTest.Browser);
        }

        return Execute<int>(request);
    }

    public RestResponse UpdateTestStatus(UpdateTestStatusRequest updateRequest)
    {
        var request = new RestRequest(EndPointsUtility.ConstructEndpoint(UnionReportingApiHttpConsts.Test, UnionReportingApiHttpConsts.Update), Method.Post);

        request.AddParameter(UnionReportingApiHttpConsts.TestIdParam, updateRequest.TestId);
        request.AddParameter(UnionReportingApiHttpConsts.StatusParam, updateRequest.Status);

        if (!string.IsNullOrEmpty(updateRequest.EndTime))
        {
            request.AddParameter(UnionReportingApiHttpConsts.EndTimeParam, updateRequest.EndTime);
        }

        return Execute(request);
    }

    public RestResponse AddTestLog(AddTestLogRequest logRequest)
    {
        var request = new RestRequest(EndPointsUtility.ConstructEndpoint(UnionReportingApiHttpConsts.Test, UnionReportingApiHttpConsts.Put, UnionReportingApiHttpConsts.Log), Method.Post);

        request.AddParameter(UnionReportingApiHttpConsts.TestIdParam, logRequest.TestId);
        request.AddParameter(UnionReportingApiHttpConsts.ContentParam, logRequest.Content);
        request.AddParameter(UnionReportingApiHttpConsts.IsExceptionParam, logRequest.IsException.ToString().ToLower());

        return Execute(request);
    }

    public RestResponse AddTestAttachment(AddTestAttachmentRequest attachmentRequest)
    {
        var request = new RestRequest(EndPointsUtility.ConstructEndpoint(UnionReportingApiHttpConsts.Test, UnionReportingApiHttpConsts.Put, UnionReportingApiHttpConsts.Attachment), Method.Post);

        request.AddQueryParameter(UnionReportingApiHttpConsts.TestIdParam, attachmentRequest.TestId);

        var body = new
        {
            content = Convert.ToBase64String(attachmentRequest.Content),
            contentType = attachmentRequest.ContentType
        };

        request.AddJsonBody(body);

        return Execute(request);
    }
}