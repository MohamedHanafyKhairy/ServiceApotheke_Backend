using Microsoft.EntityFrameworkCore;

public class PharmacistRepository : IPharmacistRepository
{
    private readonly AppDbContext _context;

    public PharmacistRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Pharmacist pharmacist)
    {
        await _context.Pharmacists.AddAsync(pharmacist);
        await _context.SaveChangesAsync();
    }

    public async Task<Pharmacist?> GetByEmailAsync(string email)
    {
        return await _context.Pharmacists
            .FirstOrDefaultAsync(x => x.Email == email);
    }


    public async Task<Pharmacist?> GetByIdAsync(Guid id)
    {
        return await _context.Pharmacists.FindAsync(id);
    }
}
