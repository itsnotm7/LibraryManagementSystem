using LibraryManagementSystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagementSystem.Application.Common.Interfaces.Repository
{
    public interface ILoanRepository
    {
        Task<List<Loan>> GetAllAsync();
        Task<Loan> GetByIdAsync(int id);
        Task AddAsync(Loan loan);
        Task UpdateAsync(Loan loan);
        Task DeleteAsync(Loan loan);
    }
}
