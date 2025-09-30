using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Interfaces
{
    public interface IRepository<T>
    {
        public void Add(T item);
        public void Remove(T item);
        public IEnumerable<T> GetAll();
        public T? GetById(int id);
    }
}
