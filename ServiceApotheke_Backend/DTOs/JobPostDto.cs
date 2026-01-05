namespace ServiceApotheke_Backend.DTOs
{
    public class JobPostDto
    {
        public Guid PharmacyId { get; set; }
        public DateTime ShiftDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public decimal Salary { get; set; }
        public bool HasTransportationAllowance { get; set; }
        public decimal? TransportationAllowanceAmount { get; set; }
        public string Notes { get; set; }
    }

}
