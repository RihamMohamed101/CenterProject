using System.ComponentModel.DataAnnotations;

namespace CenterProject.ViewModel
{
    public class SignUpViewModel
    {

        public string Email { get; set; }


        [DataType(DataType.Password)]
        public string Password { get; set; }


        [DataType(DataType.Password)]
        [Compare(nameof(Password) , ErrorMessage ="Required Password")]
        public string RePassword { get; set; }


        public bool IsAgree { get; set; }

    }
}
