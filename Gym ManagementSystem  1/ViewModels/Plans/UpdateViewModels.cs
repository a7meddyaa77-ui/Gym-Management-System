using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using System.ComponentModel.DataAnnotations;

namespace Gym_ManagementSystem__1.ViewModels.Plans
{
    public class UpdateViewModels
    {
        [Display(Name ="Plan")]
        public string PlanName { get; set; } = default!;
        [Required(ErrorMessage = "Description is Requires")]
        [StringLength(200,MinimumLength =5,ErrorMessage ="Description must be between 5 and 200 char")]
        public string Description { get; set; } = default!;

        [Required(ErrorMessage = "DurationDays is Requires")]
        [Range(1,365,ErrorMessage = "DurationDays must be between 1 and 365 days ")]
        [Display(Name = "Duration(days)")]
        public int DurationDays { get; set; }
        [Required(ErrorMessage = "Price is Requires")]
        [Range(0.01, 10000, ErrorMessage = "Price must be Greater than 0 ")]
        [Display(Name = "Price(EGP)")]
        public decimal Price { get; set; }
    }
}
