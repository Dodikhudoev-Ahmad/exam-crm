using System;
using Infrastructure.DataContext;
using Dapper;
using Domain.Models;
using Infrastructure.Interfaces;

namespace Infrastructure.Services
{
    public class StudentGroupService : IStudentGroupService
    {
        private readonly Data _datacontext = new();

        public async Task<bool> AddStudentToGroupAsync(int studentId, int groupId)
        {
            using var connection = _datacontext.GetConnection();
            var exists = await connection.QueryFirstOrDefaultAsync<StudentGroup>(
                "select * from studentgroups where studentid=@studentId and groupid=@groupId", new { studentId, groupId });
            if (exists != null)
                return false;
            var sql = "insert into studentgroups (StudentId, GroupId) values (@studentId, @groupId)";
            await connection.ExecuteAsync(sql, new { studentId, groupId });
            return true;
        }

        public async Task<bool> RemoveStudentFromGroupAsync(int studentId, int groupId)
        {
            using var connection = _datacontext.GetConnection();
            await connection.ExecuteAsync("delete from studentgroups where studentid = @studentId and groupid = @groupId", new { studentId, groupId });
            return true;
        }

        public async Task<List<StudentGroup>> GetStudentGroupsAsync(int studentId)
        {
            using var connection = _datacontext.GetConnection();
            var result = await connection.QueryAsync<StudentGroup>("select * from studentgroups where studentid = @studentId", new { studentId });
            return result.ToList();
        }

        
    }
}
