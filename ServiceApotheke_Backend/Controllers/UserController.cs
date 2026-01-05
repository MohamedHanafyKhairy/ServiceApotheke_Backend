//using Microsoft.AspNetCore.Mvc;
//using ServiceApotheke_Backend.DTOs;
//using ServiceApotheke_Backend.Enums;

//[ApiController]
//[Route("api/[controller]")]
//public class UserController : ControllerBase
//{
//    private readonly IUserRepository _userRepo;

//    public UserController(IUserRepository userRepo)
//    {
//        _userRepo = userRepo;
//    }

//    [HttpGet]
//    public async Task<IActionResult> GetAll()
//    {
//        var users = await _userRepo.GetAllAsync();
//        return Ok(users);
//    }

//    [HttpGet("{id}")]
//    public async Task<IActionResult> GetById(Guid id)
//    {
//        var user = await _userRepo.GetByIdAsync(id);
//        if (user == null) return NotFound();
//        return Ok(user);
//    }

//    [HttpPost]
//    public async Task<IActionResult> Create([FromBody] UserCreateDto dto)
//    {
//        var existing = await _userRepo.GetByEmailAsync(dto.Email);
//        if (existing != null) return BadRequest("Email already exists.");

//        var user = new User
//        {
//            Id = Guid.NewGuid(),
//            Name = dto.Name,
//            Email = dto.Email,
//            Phone = dto.Phone,
//            Address = dto.Address,
//            Role = Enum.Parse<UserRole>(dto.Role, true),
//            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
//            IsActive = true,
//            CreatedAt = DateTime.UtcNow
//        };

//        await _userRepo.AddAsync(user);
//        return Ok(user);
//    }

//    [HttpPut("{id}")]
//    public async Task<IActionResult> Update(Guid id, [FromBody] UserUpdateDto dto)
//    {
//        var user = await _userRepo.GetByIdAsync(id);
//        if (user == null) return NotFound();

//        user.Name = dto.Name ?? user.Name;
//        user.Phone = dto.Phone ?? user.Phone;
//        user.Address = dto.Address ?? user.Address;

//        await _userRepo.UpdateAsync(user);
//        return Ok(user);
//    }

//    [HttpDelete("{id}")]
//    public async Task<IActionResult> Delete(Guid id)
//    {
//        await _userRepo.DeleteAsync(id);
//        return NoContent();
//    }
//}
