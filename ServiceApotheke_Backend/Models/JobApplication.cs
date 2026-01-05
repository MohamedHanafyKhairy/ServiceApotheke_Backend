using ServiceApotheke_Backend.Enums;

namespace ServiceApotheke_Backend.Models
{
    public class JobApplication
    {
        public Guid Id { get; set; }

        public Guid JobPostId { get; set; }
        public Guid PharmacistId { get; set; }

        public ApplicationStatus Status { get; set; }

        public DateTime AppliedAt { get; set; }
    }

}
