public class PharmacyRegisterDto
{
    public string PharmacyName { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }

    public string Phone { get; set; }
    public string Address { get; set; }
    public string Country { get; set; }

    public string LicenseNumber { get; set; }
}
public class PharmacyLoginDto
{
    public string Email { get; set; }
    public string Password { get; set; }
}
public class PharmacyDto
{
    public Guid Id { get; set; }
    public string PharmacyName { get; set; }
    public string Email { get; set; }
    public bool IsVerified { get; set; }
}
