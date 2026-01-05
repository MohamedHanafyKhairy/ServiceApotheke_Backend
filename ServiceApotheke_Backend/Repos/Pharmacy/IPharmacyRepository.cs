public interface IPharmacyRepository
{
    Task<Pharmacy?> GetByEmailAsync(string email);
    Task<Pharmacy?> GetByIdAsync(Guid id);
    Task AddAsync(Pharmacy pharmacy);
}
