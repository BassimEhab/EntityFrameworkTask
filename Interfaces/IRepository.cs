using EntityFrameworkTask.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityFrameworkTask.Interfaces
{
    public interface IRepository<T> where T : class
    {
        public IEnumerable<T> GetAll();
        public void Add(T obj);
        public void Update(T obj);
        public void Delete(int Id);
        public void save();
    }
}
