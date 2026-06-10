using System.ComponentModel.DataAnnotations;

namespace CenterProject.ViewModel
{
    public class CreateUserViewModel
    {


        public string Id { get; set; }
        [Required(ErrorMessage = "email required")]
       
        public string Email { get; set; }

        [DataType(DataType.Password)]
        public string Password { get; set; }

       
        public string? SelectedRole { get; set; }

        public List<string> AvailableRoles { get; set; } = new List<string>();

        public CreateUserViewModel()
        {
            Id = Guid.NewGuid().ToString();
        }
    }
}
