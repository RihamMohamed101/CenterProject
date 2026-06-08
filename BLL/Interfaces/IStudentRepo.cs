using DAL.DomainModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Interfaces
{
    public interface IStudentRepo:IGenaricRepo<Student>
    {

       List<Student> Search(string search);
    }
}
