using System;
using Domain.Models;

namespace Infrastructure.Interfaces
{
    public interface IStudentGroupService
    {
        Task<bool> AddStudentToGroupAsync(int studentId, int groupId);
        Task<bool> RemoveStudentFromGroupAsync(int studentId, int groupId);
        Task<List<StudentGroup>> GetStudentGroupsAsync(int studentId);
    }
}
