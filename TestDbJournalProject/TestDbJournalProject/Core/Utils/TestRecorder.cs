using Aquality.Selenium.Core.Logging;
using NUnit.Framework.Interfaces;
using TestDbJournalProject.Core.Models;
using TestDbJournalProject.ProjectUnionReporting.Models;
using TestDbJournalProject.ProjectUnionReporting.Models.TestData;
using TestDbJournalProject.ProjectUnionReporting.Repositories;

namespace TestDbJournalProject.Core.Utils;

public static class TestRecorder
{
    public static Test RecordTestFromContext(TestContext testContext, DateTime startTime, DateTime endTime, StatusIds statusIds)
    {
        var testRepo = new TestRepository();
        
        var statusId = testContext.Result.Outcome.Status switch
        {
            TestStatus.Passed => statusIds.Passed,
            TestStatus.Failed => statusIds.Failed,
            TestStatus.Skipped => statusIds.Skipped,
            _ => statusIds.Skipped
        };

        var sessionSettings = ConfigManager.Instance.GetConfig().SessionSettings;
        
        var author = GetOrCreateAuthor(sessionSettings.AuthorInfo);
        var project = GetOrCreateProject(sessionSettings.ProjectInfo);
        var session = GetOrCreateSession($"{DateTime.UtcNow:yyyyMMddHHmmss}", sessionSettings.ProjectInfo.BuildNumber);
        
        var test = new Test
        {
            Name = testContext.Test.Name,
            MethodName = testContext.Test.MethodName,
            ProjectId = project.Id,
            SessionId = session.Id,
            StartTime = startTime,
            EndTime = endTime,
            Env = Environment.UserName,
            Browser = sessionSettings.Browser,
            AuthorId = author.Id,
            StatusId = statusId
        };
        
        test.Id = testRepo.Create(test);
        
        return test;
    }

    public static Author GetOrCreateAuthor(AuthorInfo authorInfo)
    {
        var authorRepo = new AuthorRepository();
        var author = authorRepo.GetAll()
            .FirstOrDefault(
                author => (author.Login == authorInfo.Login || author.Email == authorInfo.Email) && author.Name == authorInfo.Name);

        if (author != null)
        {
            return author;
        }
        
        Logger.Instance.Debug($"Author {authorInfo.Login} not found. Creating new one.");

        var newAuthor = new Author
        {
            Name = authorInfo.Name,
            Login = authorInfo.Login,
            Email = authorInfo.Email
        };
        
        newAuthor.Id = authorRepo.Create(newAuthor);
        return newAuthor;
    }

    public static Project GetOrCreateProject(ProjectInfo projectInfo)
    {
        var projectRepo = new ProjectRepository();
        var project = projectRepo.GetAll().FirstOrDefault(project => project.Name == projectInfo.Name);
        
        if (project != null)
        {
            return project;
        }

        Logger.Instance.Debug($"Project {projectInfo.Name} not found. Creating new project");
        
        var newProject = new Project { Name = projectInfo.Name };
        newProject.Id = projectRepo.Create(newProject);
        return newProject;
    }

    public static Session GetOrCreateSession(string sessionKey, long? buildNumber)
    {
        var sessionRepo = new SessionRepository();
        var session = sessionRepo.GetAll()
            .FirstOrDefault(session => session.SessionKey == sessionKey && session.BuildNumber == buildNumber);
        
        if (session != null)
        {
            return session;
        }
        
        Logger.Instance.Debug($"Session {sessionKey} not found. Creating new session.");

        var newSession = new Session
        {
            SessionKey = sessionKey,
            CreatedTime = DateTime.UtcNow,
            BuildNumber = buildNumber
        };

        newSession.Id = sessionRepo.Create(newSession);
        return newSession;
    }
}