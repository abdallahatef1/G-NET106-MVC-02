using GymSystemC49.Enums;
using static System.Collections.Specialized.BitVector32;

namespace GymSystemC49.Models
{
    public class Trainer : GymUser
    {
        public DateTime HireDate { get; set; }
        public Specialities Specialities { get; set; }

        #region RelationShips
        public ICollection<Session> TrainerSessions { get; set; } = new HashSet<Session>();
        #endregion
    }
}
