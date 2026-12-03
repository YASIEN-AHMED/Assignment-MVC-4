using System.ComponentModel.DataAnnotations;
using GymManagement.Entities.Enums;

namespace C48GYM_System_FrontRepo.Models
{
    public class MemberViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public Gender Gender { get; set; }
    }

    public class CreateMemberViewModel
    {
        [Required]
        [StringLength(50, MinimumLength = 2)]
        public string Name { get; set; } = default!;

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = default!;

        [Required]
        [StringLength(11)]
        [RegularExpression(@"^(010|011|012|015)[0-9]{8}$", ErrorMessage = "Phone must be a valid Egyptian number (010, 011, 012 or 015 followed by 8 digits).")]
        public string Phone { get; set; } = default!;

        [Required]
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }

        [Required]
        public Gender Gender { get; set; }

        [Range(1, 9000)]
        public int BuildingNumber { get; set; }

        [Required]
        [StringLength(100)]
        public string Street { get; set; } = default!;

        [Required]
        [StringLength(50)]
        public string City { get; set; } = default!;
    }

    public class UpdateMemberViewModel
    {
        [Required]
        [StringLength(50, MinimumLength = 2)]
        public string Name { get; set; } = default!;

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = default!;

        [Required]
        [StringLength(11)]
        [RegularExpression(@"^(010|011|012|015)[0-9]{8}$", ErrorMessage = "Phone must be a valid Egyptian number (010, 011, 012 or 015 followed by 8 digits).")]
        public string Phone { get; set; } = default!;

        [Range(1, 9000)]
        public int BuildingNumber { get; set; }

        [Required]
        [StringLength(100)]
        public string Street { get; set; } = default!;

        [Required]
        [StringLength(50)]
        public string City { get; set; } = default!;
    }

    public class MemberDetailsViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public Gender Gender { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Address { get; set; } = default!;
        public string? PlanName { get; set; }
        public string? MembershipStatus { get; set; }
        public DateTime? MembershipStartDate { get; set; }
        public DateTime? MembershipEndDate { get; set; }
    }
}
