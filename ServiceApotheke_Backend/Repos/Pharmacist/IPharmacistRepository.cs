public interface IPharmacistRepository
{
    Task<Pharmacist?> GetByEmailAsync(string email);
    Task<Pharmacist?> GetByIdAsync(Guid id);
    Task AddAsync(Pharmacist pharmacist);
}
