using EntityFrameworkTask.Context;
using EntityFrameworkTask.Interfaces;
using EntityFrameworkTask.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityFrameworkTask.CRUD
{
    internal class Repository<T> : IRepository<T> where T : class
    {
        private readonly ApplicationDbContext _context;
        private readonly DbSet<T> dbset;
        public Repository(ApplicationDbContext context)
        {
            _context = context;
            dbset = context.Set<T>();
        }

        public void Add(T obj)
        {
            dbset.Add(obj);
        }

        public void Delete(int Id)
        {
            var record =dbset.Find(Id);
            dbset.Remove(record);
        }

        public IEnumerable<T> GetAll()
        {
           return dbset.AsQueryable();
        }

        public void save()
        {
            _context.SaveChanges();
        }

        public void Update(T obj)
        {
            dbset.Update(obj);
        }
    }



}
