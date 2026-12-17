using System.ComponentModel.DataAnnotations;

namespace C48MVCProjectG01.ViewModels.AccountViewModels;

    public class ForgetPasswordViewModel
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Enter a valid email")]
        public string Email { get; set; } = null!;
    }

