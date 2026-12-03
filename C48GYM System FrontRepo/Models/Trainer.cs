using GymManagement.Entities.Enums;

namespace C48GYM_System_FrontRepo.Models
{
    public class Trainer
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public DateTime DateOfBirth { get; set; }
        public Gender Gender { get; set; }
        public Address Address { get; set; } = new();
        public DateTime HireDate { get; set; }
        public Specialties Speciality { get; set; }

        public ICollection<Session> Sessions { get; set; } = new List<Session>();
    }
}
