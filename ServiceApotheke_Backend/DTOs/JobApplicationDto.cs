namespace ServiceApotheke_Backend.DTOs
{
    public class JobApplicationDto
    {
        public Guid JobPostId { get; set; }
        public Guid PharmacistId { get; set; }
        public string Status { get; set; }
    }

}
