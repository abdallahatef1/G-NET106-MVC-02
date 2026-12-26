using GymSystemC49.Enums;
using System.Reflection;

namespace GymSystemC49.Models
{
    public class GymUser : BaseEntity
    {
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public DateOnly DateOfBirth { get; set; }
        public Address Address { get; set; } = default!;
        public Gender Gender { get; set; }
    }
}
