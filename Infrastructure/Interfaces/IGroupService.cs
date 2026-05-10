using System;
using Domain.DTOs;
using Domain.Models;
namespace Infrastructure.Interfaces
{
    public interface IGroupService
    {
        Task <List<Group>> GetGroupsAsync();
        Task <bool> AddGroupAsync(Group group);
        Task <bool> DeleteGroupAsync(int id);
        Task <bool> UpdateGroupAsync(Group group);
        Task<Group?> GetGroupByIdAsync(int id);
        Task<List<TopStudentDto>> GetTopStudentsAsync(int groupId);
    }
}
