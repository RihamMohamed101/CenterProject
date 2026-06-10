using System.ComponentModel.DataAnnotations;

namespace CenterProject.ViewModel
{
    public class ResetViewModel
    {

        [DataType(DataType.Password)]
        public string Password { get; set; }


        [DataType(DataType.Password)]
        [Compare(nameof(Password), ErrorMessage = "Required Password")]
        public string RePassword { get; set; }


    }
}
