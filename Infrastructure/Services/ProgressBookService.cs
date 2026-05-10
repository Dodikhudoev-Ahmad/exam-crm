using System;
using Dapper;
using Domain;
using Domain.Models;
using Infrastructure.DataContext;
namespace Infrastructure.Services
{
    public class ProgressBookService
    {
        private readonly Data _dataContext = new();

        public async Task<bool> AddProgressBookAsync(ProgressBook progressBook)
        {
            using var connection = _dataContext.GetConnection();
            if (progressBook.Grade < 1 || progressBook.Grade > 5) 
                return false;
            if (progressBook.LateMinutes < 0 || progressBook.LateMinutes > 120) 
                return false;
            var sql = "insert into progressbook (Grade, StudentId,IsAttended, Date, GroupId,Notes,LateMinutes, UpdateByUserId) values (@Grade, @StudentId,@IsAttended, @Date, @GroupId, @Notes,@LateMinutes, @UpdateByUserId)";
            await connection.ExecuteAsync(sql, progressBook);
            return true;
        }

        public async Task<bool> UpdateProgressBookAsync(ProgressBook progressBook)
        {
            using var connection = _dataContext.GetConnection();
            var sql = "update progressbook set Grade =@Grade, IsAttended= @IsAttended, Notes =@Notes, LateMinutes=@LateMinutes where id =@Id";
            await connection.ExecuteAsync(sql, progressBook);
            return true;
        }

        public async Task<List<ProgressBook>> GetProgressByStudentAsync(int studentId)
        {
            using var connection = _dataContext.GetConnection();
            var result = await connection.QueryAsync<ProgressBook>("select * from progressbook where studentid =@studentId", new { studentId });
            return result.ToList();
        }

        public async Task<List<ProgressBook>> GetProgressByGroupAsync(int groupId)
        {
            using var connection = _dataContext.GetConnection();
            var result = await connection.QueryAsync<ProgressBook>("select * from progressbook where groupid= @groupId", new { groupId });
            return result.ToList();
        }
    }
}
