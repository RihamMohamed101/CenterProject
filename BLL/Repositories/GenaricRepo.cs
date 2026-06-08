using BLL.Interfaces;
using DAL.Data;
using DAL.DomainModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Repositories
{
    public class GenaricRepo<T>:IGenaricRepo<T> where T : ModelBase
    {

        private protected readonly AppDbContext _db;


        public GenaricRepo(AppDbContext db)
        {
            _db = db;
        }


        public virtual void Add(T entity)
        {

            _db.Add(entity);
      

        }

        public void Delete(T entity)
        {
            _db.Remove(entity);
        }



        public virtual List<T> GetAll()
        {
            return _db.Set<T>().ToList();
        }

        public T GetById(int id)
        {
            return _db.Set<T>().Find(id);
        }

        public void Update(T entity)
        {
            _db.Update(entity);
        }

    }
}
