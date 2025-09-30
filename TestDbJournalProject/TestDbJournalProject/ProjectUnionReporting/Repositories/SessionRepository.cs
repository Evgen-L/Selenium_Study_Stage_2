using System.Data;
using TestDbJournalProject.Core;
using TestDbJournalProject.ProjectUnionReporting.Models;

namespace TestDbJournalProject.ProjectUnionReporting.Repositories;

public class SessionRepository : GenericDbRepository<Session>
{
    protected override string TableName => "session";

    protected override Session MapEntity(IDataReader reader)
    {
        return MapEntityAuto(reader);
    }
}