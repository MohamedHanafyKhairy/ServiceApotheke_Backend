public class PharmacistRegisterDto
{
    public string FullName { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }

    public string Phone { get; set; }
    public string Address { get; set; }

    public bool HasTransportation { get; set; }
    public string? TransportationType { get; set; }
    public bool HasDrivingLicense { get; set; }

    public int MaxDistanceKm { get; set; }
    public int AvailableDaysPerWeek { get; set; }
    public string Country { get; set; }
}
public class PharmacistLoginDto
{
    public string Email { get; set; }
    public string Password { get; set; }
}


public class PharmacistDto
{
    public Guid Id { get; set; }
    public string FullName { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public bool IsProfileCompleted { get; set; }
}
