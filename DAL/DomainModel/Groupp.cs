using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DAL.DomainModel
{
    public class Groupp:ModelBase
    {

        public string Name { get; set; } 

        public string? Schedule { get; set; } 

        public int MaxStudents { get; set; }

        [DataType(DataType.Currency)]
        public decimal Price { get; set; }
    }
}
