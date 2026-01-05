using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/pharmacists")]
public class PharmacistController : ControllerBase
{
    private readonly IPharmacistRepository _repo;

    public PharmacistController(IPharmacistRepository repo)
    {
        _repo = repo;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(PharmacistRegisterDto dto)
    {
        var exists = await _repo.GetByEmailAsync(dto.Email);
        if (exists != null)
            return BadRequest("Email already exists");

        var pharmacist = new Pharmacist
        {
            Id = Guid.NewGuid(),
            FullName = dto.FullName,
            Email = dto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Phone = dto.Phone,
            Address = dto.Address,
            HasTransportation = dto.HasTransportation,
            TransportationType = dto.TransportationType,
            HasDrivingLicense = dto.HasDrivingLicense,
            MaxDistanceKm = dto.MaxDistanceKm,
            AvailableDaysPerWeek = dto.AvailableDaysPerWeek,
            Country = dto.Country,
            IsProfileCompleted = true,
            CreatedAt = DateTime.UtcNow
        };

        await _repo.AddAsync(pharmacist);
        return Ok("Pharmacist registered successfully");
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(PharmacistLoginDto dto)
    {
        var pharmacist = await _repo.GetByEmailAsync(dto.Email);
        if (pharmacist == null)
            return Unauthorized("Invalid email or password");

        var valid = BCrypt.Net.BCrypt.Verify(dto.Password, pharmacist.PasswordHash);
        if (!valid)
            return Unauthorized("Invalid email or password");

        return Ok(new
        {
            pharmacist.Id,
            pharmacist.FullName,
            pharmacist.Email
        });
    }
}
