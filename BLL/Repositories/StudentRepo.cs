using BLL.Interfaces;
using DAL.Data;
using DAL.DomainModel;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Repositories
{
    public class StudentRepo : GenaricRepo<Student>, IStudentRepo
    {



        public StudentRepo(AppDbContext db) : base(db)
        {
        }


        public override void Add(Student entity)
        {
            entity.Code = GenerateUniqueStudentCode();
            base.Add(entity);
        }

        public override List<Student> GetAll()
        {
            return _db.Students.Include(x=>x.Group).ToList();
        }

        public List<Student> Search(string search)
        {
            return _db.Students.Include(x => x.Group).Where(s => s.FullName.Contains(search.ToLower())).ToList();
        }

        private string GenerateUniqueStudentCode()
        {

            string shortGuid = Guid.NewGuid().ToString().Substring(0, 8).ToUpper();

            return $"POM-{shortGuid}";
        }


    }
}
