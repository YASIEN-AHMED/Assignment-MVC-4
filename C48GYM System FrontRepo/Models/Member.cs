using GymManagement.Entities.Enums;

namespace C48GYM_System_FrontRepo.Models
{
    public class Member
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public DateTime DateOfBirth { get; set; }
        public Gender Gender { get; set; }
        public Address Address { get; set; } = new();
        public DateTime JoinDate { get; set; }
        public string? Photo { get; set; }

        public ICollection<Membership> Memberships { get; set; } = new List<Membership>();
    }
}
