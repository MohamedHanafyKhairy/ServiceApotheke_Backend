namespace ServiceApotheke_Backend.DTOs
{
    public class ShiftDto
    {
        public Guid JobPostId { get; set; }
        public Guid PharmacistId { get; set; }
        public string Status { get; set; }
        public DateTime? CheckInTime { get; set; }
        public DateTime? CheckOutTime { get; set; }
        public string PharmacistNotes { get; set; }
    }

}
