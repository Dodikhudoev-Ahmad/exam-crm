using System;
using Dapper;
using Domain.Models;
using Infrastructure.Interfaces;
using Infrastructure.DataContext;

namespace Infrastructure.Services
{
    public class StudentService : IStudentService
    {
        private readonly Data _datacontext = new();
        
        public async Task<List<Student>> GetStudentsAsync()
        {
            using var connection = _datacontext.GetConnection();
            var sql = "select * from students";
            var students =  await connection.QueryAsync<Student>(sql);
            return students.ToList();
        }

        public async Task<Student?> GetStudentByIdAsync(int id)
        {
            using var connection = _datacontext.GetConnection();
            var sql = "select * from students where id = @id";
            return await connection.QueryFirstOrDefaultAsync<Student?>(sql, new { id });
        }

        public async Task<bool> AddStudentAsync(Student student)
        {
            using var connection = _datacontext.GetConnection();
            var sql = "insert into students (FirstName, LastName,Phone,Email) values (@FirstName, @LastName,@Phone,@Email)";
            await connection.ExecuteAsync(sql, student);
            return true;
        }

        public async Task<bool> DeleteStudentAsync(int id)
        {
            using var connection = _datacontext.GetConnection();
            var sql = "delete from students where id = @id";
            await connection.ExecuteAsync(sql, new { id });
            return true;
        }

        public async Task<bool> UpdateStudentAsync(Student student)
        {
            using var connection = _datacontext.GetConnection();
            var sql = "update students set FirstName = @FirstName, LastName = @LastName,Phone = @Phone,Email = @Email where id = @id";
            await connection.ExecuteAsync(sql, student);
            return true;
        }
    }
}
