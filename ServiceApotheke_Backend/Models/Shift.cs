using ServiceApotheke_Backend.Enums;

namespace ServiceApotheke_Backend.Models
{
    public class Shift
    {
        public Guid Id { get; set; }

        public Guid JobPostId { get; set; }
        public Guid PharmacistId { get; set; }

        public ShiftStatus Status { get; set; }

        public DateTime? CheckInTime { get; set; }
        public DateTime? CheckOutTime { get; set; }

        public string PharmacistNotes { get; set; }

        public DateTime CreatedAt { get; set; }
    }

}
