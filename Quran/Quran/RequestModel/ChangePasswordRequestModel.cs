using System.ComponentModel.DataAnnotations;

namespace Quran.RequestModel
{
    public class ChangePasswordRequestModel
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress]
        public string Email { get; set; }
        [Required(ErrorMessage = "NewPassword is required")]
        [StringLength(40, MinimumLength = 6, ErrorMessage = "Password must have a minimum of 6 characters")]
        [Compare("ConfirmNewPassword", ErrorMessage = "Password does not match")]
        [DataType(DataType.Password)]
        [Display(Name ="New Password")]
        public string NewPassword { get; set; }
        [Required(ErrorMessage = "ConfirmNewPassword is required")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm New Password")]
        public string ConfirmNewPassword { get; set; }
    }
}
