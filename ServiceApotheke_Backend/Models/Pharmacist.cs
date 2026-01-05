public class Pharmacist
{
    public Guid Id { get; set; }

    public string FullName { get; set; }
    public string Email { get; set; }
    public string PasswordHash { get; set; }

    public string Phone { get; set; }
    public string Address { get; set; }

    public string GraduationCertificatePath { get; set; }
    public bool HasTransportation { get; set; }
    public string? TransportationType { get; set; }

    public bool HasDrivingLicense { get; set; }
    public string TaxNumber { get; set; }

    public int MaxDistanceKm { get; set; }
    public int AvailableDaysPerWeek { get; set; }

    public string Bio { get; set; }
    public string Country { get; set; }

    public bool IsProfileCompleted { get; set; }
    public DateTime CreatedAt { get; set; }
}
