public class Pharmacy
{
    public Guid Id { get; set; }

    public string PharmacyName { get; set; }
    public string Email { get; set; }
    public string PasswordHash { get; set; }

    public string Phone { get; set; }
    public string Address { get; set; }
    public string Country { get; set; }

    public string LicenseNumber { get; set; }

    public bool IsVerified { get; set; }
    public DateTime CreatedAt { get; set; }
}
