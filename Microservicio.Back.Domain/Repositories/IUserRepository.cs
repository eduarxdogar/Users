using Microservicio.Back.Domain.Entities;


namespace Microservicio.Back.Domain.Repositories
{
    public interface IUserRepository
    {
        Task<User> GetByIdAsync(Guid id);
        Task<List<User>> GetAllAsync();
        Task<User> CreateAsync(User usuario);
        Task UpdateAsync(User usuario);
        Task DeleteAsync(Guid id);
    }
}
