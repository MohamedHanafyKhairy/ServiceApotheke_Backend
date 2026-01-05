using ServiceApotheke_Backend.Enums;

namespace ServiceApotheke_Backend.Models
{
    public class JobPost
    {
        public Guid Id { get; set; }
        public Guid PharmacyId { get; set; }

        public DateTime ShiftDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }

        public decimal Salary { get; set; }

        public bool HasTransportationAllowance { get; set; }
        public decimal? TransportationAllowanceAmount { get; set; }

        public string Notes { get; set; }

        public JobStatus Status { get; set; }

        public DateTime CreatedAt { get; set; }
    }

}
