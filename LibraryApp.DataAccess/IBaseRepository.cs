using System.Collections.Generic;

namespace LibraryApp.DataAccess
{
    public interface IBaseRepository<T>
    {
        List<T> GetAll();
        T GetById(int id);
        int Add(T entity);
        void Update(T entity);
        void Delete(int id);
    }
}
