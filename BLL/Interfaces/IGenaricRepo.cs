using DAL.DomainModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Interfaces
{
    public interface IGenaricRepo<T> where T : ModelBase
    {
        public void Add(T Entity);
        public void Update(T Entity);
        public void Delete(T Entity);
        public List<T> GetAll();
        public T GetById(int id);
    }
}
