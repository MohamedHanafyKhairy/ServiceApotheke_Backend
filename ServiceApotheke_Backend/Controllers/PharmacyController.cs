using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/pharmacies")]
public class PharmacyController : ControllerBase
{
    private readonly IPharmacyRepository _repo;

    public PharmacyController(IPharmacyRepository repo)
    {
        _repo = repo;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(PharmacyRegisterDto dto)
    {
        var exists = await _repo.GetByEmailAsync(dto.Email);
        if (exists != null)
            return BadRequest("Email already exists");

        var pharmacy = new Pharmacy
        {
            Id = Guid.NewGuid(),
            PharmacyName = dto.PharmacyName,
            Email = dto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Phone = dto.Phone,
            Address = dto.Address,
            Country = dto.Country,
            LicenseNumber = dto.LicenseNumber,
            IsVerified = false,
            CreatedAt = DateTime.UtcNow
        };

        await _repo.AddAsync(pharmacy);
        return Ok("Pharmacy registered successfully");
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(PharmacyLoginDto dto)
    {
        var pharmacy = await _repo.GetByEmailAsync(dto.Email);
        if (pharmacy == null)
            return Unauthorized("Invalid email or password");

        var valid = BCrypt.Net.BCrypt.Verify(dto.Password, pharmacy.PasswordHash);
        if (!valid)
            return Unauthorized("Invalid email or password");

        return Ok(new PharmacyDto
        {
            Id = pharmacy.Id,
            PharmacyName = pharmacy.PharmacyName,
            Email = pharmacy.Email,
            IsVerified = pharmacy.IsVerified
        });
    }
}
