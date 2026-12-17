using GymSystem.MailHelper;
using System.ComponentModel.DataAnnotations;

namespace GymSystem.ViewModels.AccountView
{
    public class ResetPasswordViewModel
    {
        
        public string Email{ get; set; }
        public string Token { get; set; }
        [Required(ErrorMessage = "Password Is Required")]
        [Display(Name = "New Password")]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; }
        [Display(Name = " Confirmed Password")]
        [DataType(DataType.Password)]
        [Required(ErrorMessage = "Confirmed Password Is Required")]
        [Compare("NewPassword",ErrorMessage ="Passwords Don't Match")]
        public string ConfirmPassword { get; set; }


    }
}
