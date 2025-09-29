using System.Data;

namespace TestDbJournalProject.Core;

public abstract class GenericDbRepository<T> where T : class
{
    protected const string LastIdQuery = "SELECT LAST_INSERT_ID();";
    public abstract long Create(T entity);
    public abstract T? GetById(long id);
    public abstract IEnumerable<T> GetAll();
    public abstract void Update(T entity);
    public abstract void Delete(long id);

    protected abstract T Map(IDataReader reader);
}