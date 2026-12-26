namespace GymSystemC49.Models
{
    public class Member : GymUser
    {
        public string? Photo { get; set; }

        public ICollection<MemberShip> MemberSubscriptions { get; set; } = new HashSet<MemberShip>();
    }
}

