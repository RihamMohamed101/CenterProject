using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Interfaces
{
    public interface IUnitOfWork: IDisposable
    {

       public IStudentRepo StudentRepo { get; set; }
       public IGroupRepo GroupRepo { get; set; }


        public int Complete();

        public void Dispose();

    }
}
