using Microservicio.Back.Domain.Entities;
using Microservicio.Back.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace MiMicroservicio.Back.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<User> CreateAsync(User user)
        {
          await _context.Users.AddAsync(user);
          await _context.SaveChangesAsync();
          return user;

        }

        public async Task DeleteAsync(Guid id)
        {
           var user = await GetByIdAsync(id);
            if (user != null) {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
            }
        }

        public Task<List<User>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<User> GetByIdAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public Task UpdateAsync(User usuario)
        {
            throw new NotImplementedException();
        }
    }
}
