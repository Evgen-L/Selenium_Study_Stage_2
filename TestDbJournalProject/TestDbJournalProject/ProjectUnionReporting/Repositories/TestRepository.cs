using System.Data;
using TestDbJournalProject.Core;
using TestDbJournalProject.ProjectUnionReporting.Models;

namespace TestDbJournalProject.ProjectUnionReporting.Repositories;

public class TestRepository : GenericDbRepository<Test>
{
    protected override string TableName => "test";

    protected override Test MapEntity(IDataReader reader)
    {
        return new Test
        {
            Id = Convert.ToInt64(reader[GetColumnName("Id")]),
            Name = reader[GetColumnName("Name")].ToString() ?? string.Empty,
            StatusId = reader[GetColumnName("StatusId")] as int?,
            MethodName = reader[GetColumnName("MethodName")].ToString() ?? string.Empty,
            ProjectId = Convert.ToInt64(reader[GetColumnName("ProjectId")]),
            SessionId = Convert.ToInt64(reader[GetColumnName("SessionId")]),
            StartTime = reader[GetColumnName("StartTime")] as DateTime?,
            EndTime = reader[GetColumnName("EndTime")] as DateTime?,
            Env = reader[GetColumnName("Env")].ToString() ?? string.Empty,
            Browser = reader[GetColumnName("Browser")].ToString(),
            AuthorId = reader[GetColumnName("AuthorId")] != DBNull.Value 
                ? Convert.ToInt64(reader[GetColumnName("AuthorId")]) 
                : null
        };
    }
}