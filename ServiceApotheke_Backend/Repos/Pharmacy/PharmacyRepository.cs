using Microsoft.EntityFrameworkCore;

public class PharmacyRepository : IPharmacyRepository
{
    private readonly AppDbContext _context;

    public PharmacyRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Pharmacy pharmacy)
    {
        await _context.Pharmacies.AddAsync(pharmacy);
        await _context.SaveChangesAsync();
    }

    public async Task<Pharmacy?> GetByEmailAsync(string email)
    {
        return await _context.Pharmacies
            .FirstOrDefaultAsync(x => x.Email == email);
    }

    public async Task<Pharmacy?> GetByIdAsync(Guid id)
    {
        return await _context.Pharmacies.FindAsync(id);
    }
}
