namespace GymSystemC49.Models
{
    public class Plan : BaseEntity
    {
        public string Name { get; set; } = default!;
        public int DurationDays { get; set; }
        public string Description { get; set; } = default!;
        public decimal Price { get; set; }
        public bool IsActive { get; set; }

        public ICollection<MemberShip> MemberSubscriptions { get; set; } = new HashSet<MemberShip>();
    }
}
