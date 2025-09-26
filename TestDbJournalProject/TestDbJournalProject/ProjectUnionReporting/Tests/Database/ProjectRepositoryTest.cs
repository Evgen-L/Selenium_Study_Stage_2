using Aquality.Selenium.Core.Logging;
using TestDbJournalProject.ProjectUnionReporting.Models;
using TestDbJournalProject.ProjectUnionReporting.Repositories;

namespace TestDbJournalProject.ProjectUnionReporting.Tests.Database;
/// <summary>
/// Занести строки в конфиг
/// </summary>
public class ProjectRepositoryTest
{
    [Test]
    public void ProjectCrudWorksCorrectly()
    {
        var projectRepository = new ProjectRepository();

        Logger.Instance.Info("Step 1: Creating a new project");
        var project = new Project { Name = "TestProject_" + Guid.NewGuid() };
        projectRepository.Create(project);

        var created = projectRepository.GetAll().FirstOrDefault(p => p.Name == project.Name);
        Assert.That(created, Is.Not.Null, "Project was not created in DB");

        Logger.Instance.Info("Step 2: Get a project by id");
        var fetched = projectRepository.GetById(created.Id);
        Assert.That(fetched, Is.Not.Null, "Project was not fetched by ID");
        Assert.That(fetched.Name, Is.EqualTo(project.Name), "Project name mismatch after fetch");

        Logger.Instance.Info("Step 3: Update project name");
        fetched.Name = "UpdatedProject";
        projectRepository.Update(fetched);

        var updated = projectRepository.GetById(fetched.Id);
        Assert.That(updated, Is.Not.Null, "Updated project not found");
        Assert.That(updated.Name, Is.EqualTo("UpdatedProject"), "Project name was not updated");

        Logger.Instance.Info("Step 4: Delete project by id");
        projectRepository.Delete(updated.Id);
        var deleted = projectRepository.GetById(updated.Id);
        Assert.That(deleted, Is.Null, "Project was not deleted");
    }
}