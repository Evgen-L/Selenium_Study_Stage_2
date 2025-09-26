using TestDbJournalProject.Core;

namespace TestDbJournalProject.ProjectUnionReporting.Tests.Database;

public class ConnectionTest
{
    [Test]
    public void CanConnectToDatabase()
    {
        DatabaseProvider.Instance.OpenConnection();
        Assert.That(DatabaseProvider.Instance.GetConnection().State, Is.EqualTo(System.Data.ConnectionState.Open), "Database connection did not open successfully.");
        DatabaseProvider.Instance.CloseConnection();
    }
}