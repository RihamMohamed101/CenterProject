using DAL.DomainModel;
using DAL.DomainModel.Enum;
using System.ComponentModel.DataAnnotations.Schema;

namespace CenterProject.ViewModel
{
    public class StudentViewModel
    {

        public int Id { get; set; }

        public string FullName { get; set; }

        public string Phone { get; set; }

        public string? ParentPhone { get; set; }

        public string? Code { get; set; }

        public DateTime JoinDate { get; set; }

        public StudentStatus Status { get; set; }

        public int? GroupId { get; set; }

        public Groupp? Group { get; set; }
    }
}
