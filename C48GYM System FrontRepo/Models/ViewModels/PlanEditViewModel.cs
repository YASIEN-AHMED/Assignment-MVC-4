using System.ComponentModel.DataAnnotations;

namespace C48GYM_System_FrontRepo.Models
{
    public class PlanEditViewModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Plan name")]
        public string PlanName { get; set; } = default!;

        [Range(typeof(decimal), "0.01", "9999999999999999", ErrorMessage = "Price must be greater than zero.")]
        [Display(Name = "Price")]
        public decimal Price { get; set; }

        [Range(1, 365, ErrorMessage = "Duration must be between 1 and 365 days.")]
        [Display(Name = "Duration (days)")]
        public int DurationDays { get; set; }

        [Required]
        [StringLength(500)]
        public string Description { get; set; } = default!;
    }
}
