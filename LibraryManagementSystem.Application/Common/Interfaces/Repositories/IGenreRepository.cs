using LibraryManagementSystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagementSystem.Application.Common.Interfaces.Repository
{
    public interface IGenreRepository
    {
        Task<List<Genre>> GetAllAsync();
        Task<Genre> GetByIdAsync(int id);
        Task AddAsync(Genre genre);
        Task UpdateAsync(Genre genre);
        Task DeleteAsync(Genre genre);
    }
}
