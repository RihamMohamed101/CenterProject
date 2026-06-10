using System.ComponentModel.DataAnnotations;

namespace CenterProject.ViewModel
{
    public class EditUserViewModel
    {

        public string Id { get; set; }

        [Required(ErrorMessage = "name required")]
        public string Username { get; set; }

        [Required(ErrorMessage = "email required")]
        [EmailAddress]
        public string Email { get; set; }


        public List<string> SelectedRoles { get; set; } = new List<string>();

        public List<string> AllSystemRoles { get; set; } = new List<string>();
    }
}
