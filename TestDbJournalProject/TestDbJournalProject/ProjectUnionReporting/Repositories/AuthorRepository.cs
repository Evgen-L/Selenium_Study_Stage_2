using System.Data;
using TestDbJournalProject.Core;
using TestDbJournalProject.ProjectUnionReporting.Models;

namespace TestDbJournalProject.ProjectUnionReporting.Repositories;

public class AuthorRepository : GenericDbRepository<Author>
{
    protected override string TableName => "author";

    protected override Author MapEntity(IDataReader reader)
    {
        return MapEntityAuto(reader);
    }
}