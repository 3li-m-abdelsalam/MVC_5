using System.ComponentModel.DataAnnotations;

namespace MVC_Assignment.ViewModels.Plan
{
    public class EditPlanViewModel
    {
        [Display(Name = "Name")]
        public string PlanName { get; set; }

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(200, ErrorMessage = "Description cannot exceed 200 characters.")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Duration is required.")]
        [Range(1, 365, ErrorMessage = "Duration must be between 1 and 365.")]
        [Display(Name = "Duration (days)")]
        public int DurationDays { get; set; }

        [Display(Name = "Price (EGP)")]
        [Required(ErrorMessage = "Price is required.")]
        [Range(0.01, 20000, ErrorMessage = "Price must be at least 0.01 and at most 20000.")]
        public decimal Price { get; set; }
    }
}
