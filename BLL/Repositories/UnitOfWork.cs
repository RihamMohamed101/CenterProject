using BLL.Interfaces;
using DAL.Data;
using System;
using System.Collections.Generic;
using System.Text;


namespace BLL.Repositories
{
    public class UnitOfWork:IUnitOfWork
    {
        private readonly AppDbContext _db;

        public IStudentRepo StudentRepo { get ; set ; }
        public IGroupRepo GroupRepo { get; set; }


        public UnitOfWork(AppDbContext db)
        {
           _db = db;
           StudentRepo = new StudentRepo(_db);
           GroupRepo    = new GrouppRepo(_db);
        }

        public int Complete()
        {
            return _db.SaveChanges();
        }

        public void Dispose()
        {
            _db.Dispose();
        }

       
    }
}
