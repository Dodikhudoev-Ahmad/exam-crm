using System;
using Domain;

namespace Infrastructure.Interfaces
{
    public interface IProgresBookService
    {
        Task<bool> AddProgressBookAsync(ProgressBook progressBook);
        Task<bool> UpdateProgressBookAsync(ProgressBook progressBook);
        Task<List<ProgressBook>> GetProgressByStudentAsync(int studentId);
        Task<List<ProgressBook>> GetProgressByGroupAsync(int groupId);
    }
}
