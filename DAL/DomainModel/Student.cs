using DAL.DomainModel.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace DAL.DomainModel
{
    public class Student : ModelBase
    {

        public string FullName { get; set; }

        public string Phone { get; set; } 

        public string? ParentPhone { get; set; }

        public string? Code { get; set; }

        public DateTime JoinDate { get; set; }

        public StudentStatus Status { get; set; }

        [ForeignKey("Group")]
        public int? GroupId { get; set; }

        public Groupp? Group { get; set; } 

    }
}
