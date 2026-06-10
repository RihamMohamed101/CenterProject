using System.ComponentModel.DataAnnotations;

namespace CenterProject.ViewModel
{
    public class LoginViewModel
    {

        public string Email { get; set; }


        [DataType(DataType.Password)]
        public string Password { get; set; }


        public bool RemmberMe { get; set; }
    }
}
