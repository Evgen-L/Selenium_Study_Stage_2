using System.Data;
using TestDbJournalProject.Core;
using TestDbJournalProject.ProjectUnionReporting.Models;

namespace TestDbJournalProject.ProjectUnionReporting.Repositories;

public class ProjectRepository : GenericDbRepository<Project>
{
    protected override string TableName => "project";

    protected override Project MapEntity(IDataReader reader)
    {
        return MapEntityAuto(reader);
    }
}