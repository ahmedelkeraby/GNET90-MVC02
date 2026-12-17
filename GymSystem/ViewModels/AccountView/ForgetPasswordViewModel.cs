using System.ComponentModel.DataAnnotations;

namespace GymSystem.ViewModels.AccountView
{
    public class ForgetPasswordViewModel
    {
        [Required(ErrorMessage = "Email Is Required")]
        [EmailAddress(ErrorMessage = "Enter Valid Email")]
        public string Email { get; set; }
    }
}
