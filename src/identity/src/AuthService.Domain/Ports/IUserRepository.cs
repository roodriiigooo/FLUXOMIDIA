using AuthService.Domain;
using Shared.Contracts;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AuthService.Domain.Ports
{
    public interface IUserRepository
    {
        Task AddAsync(User user);
        Task<User?> GetByUsernameAsync(string username);
        Task<User?> GetByIdAsync(Guid id);
        Task<PagedResult<User>> GetAllAsync(int pageNumber, int pageSize, string? searchTerm = null, string? role = null);
        Task UpdateAsync(User user);
    }
}