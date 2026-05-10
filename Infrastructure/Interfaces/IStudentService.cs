using System;
using Domain.Models;

namespace Infrastructure.Interfaces
{
    public interface IStudentService
    {
        Task<List<Student>> GetStudentsAsync();
        Task<Student?> GetStudentByIdAsync(int id);
        Task<bool> AddStudentAsync(Student student);
        Task<bool> DeleteStudentAsync(int id);
        Task<bool> UpdateStudentAsync(Student student);
    }
}
