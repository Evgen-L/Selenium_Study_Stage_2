using System.Data;

namespace TestDbJournalProject.Core;

public abstract class GenericDbRepository<T> where T : class
{
    public abstract void Create(T entity);
    public abstract T? GetById(int id);
    public abstract IEnumerable<T> GetAll();
    public abstract void Update(T entity);
    public abstract void Delete(int id);

    protected abstract T Map(IDataReader reader);
}