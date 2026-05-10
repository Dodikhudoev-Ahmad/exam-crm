using System;
using Domain.Models;
using Infrastructure.Interfaces;
using Infrastructure.DataContext;
using Dapper;
using Domain.DTOs;

namespace Infrastructure.Services
{
    public class GroupService : IGroupService
    {
        private readonly Data _dataContext = new();
        
        public async Task<List<TopStudentDto>> GetTopStudentsAsync(int groupId)
        {
            using var connection = _dataContext.GetConnection();
            var sql = @"select s.id, s.firstname, s.lastname, avg(p.grade) as ball
                from students s
                join progressbook p on s.id = p.studentid
                where p.groupid = @groupId
                group by s.id, s.firstname, s.lastname
                order by ball desc
                limit 5";
            var result = await connection.QueryAsync<TopStudentDto>(sql, new { groupId });
            return result.ToList();
        }
        
        
        public async Task<List<Group>> GetGroupsAsync()
        {
            using var connection = _dataContext.GetConnection();
            var sql = "select * from groups";
            var groups = await connection.QueryAsync<Group>(sql);
            return groups.ToList();
        }
        
        public async  Task <bool> AddGroupAsync(Group group)
        {
            using var connection = _dataContext.GetConnection();
            if (group.StartDate >= group.EndDate) 
                return false;
            var sql = "insert into groups (Name, StartDate, EndDate, CreatedDate) values (@Name, @StartDate, @EndDate, @CreatedDate)";
            await connection.ExecuteAsync(sql, group);
            return true;
        }
        public async Task<bool> DeleteGroupAsync(int id)
        {
            using var connection = _dataContext.GetConnection();
            var sql = "delete from groups where id = @id";
            await connection.ExecuteAsync(sql, new { id });
            return true;
        }

        public async Task<bool> UpdateGroupAsync(Group group)
        {
            using var connection = _dataContext.GetConnection();
            var sql = "update groups set Name = @Name, StartDate = @StartDate, EndDate = @EndDate, CreatedDate = @CreatedDate where id = @id";
            await connection.ExecuteAsync(sql, group);
            return true;
        }

        public async Task<Group?> GetGroupByIdAsync(int id)
        {
            using var connection = _dataContext.GetConnection();
            var sql = "select * from groups where id = @id";
            return await connection.QueryFirstOrDefaultAsync<Group?>(sql, new { id });
        }
    }
}
