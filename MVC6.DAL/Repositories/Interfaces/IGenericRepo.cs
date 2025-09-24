namespace MVC6.DAL.Repositories.Interfaces
{
    public interface IGenericRepo<T> where T : class
    {
        IEnumerable<T> GetAll();
        IEnumerable<T> GetPaged(int page, int pageSize);
        T? GetById(int id);
        void Add(T entity);
        void Update(T entity);
        void Delete(int id);
      
    }
}
