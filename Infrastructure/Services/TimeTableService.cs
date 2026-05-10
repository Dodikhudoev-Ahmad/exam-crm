using System;
using Domain.Models;
using Infrastructure.DataContext;
using Infrastructure.Interfaces;
using Dapper;
namespace Infrastructure.Services
{
    public class TimeTableService : ITimeTable
    {
        private readonly Data _datacontext = new();
        
        public async Task<List<TimeTable>> GetTimeTableAsync()
        {
            using var connection = _datacontext.GetConnection();
            var result = await connection.QueryAsync<TimeTable>("select * from timetable");
            return result.ToList();
        }

        public async Task<bool> AddTimeTableAsync(TimeTable timeTable)
        {
            using var connection = _datacontext.GetConnection();
            if (timeTable.FromTime >= timeTable.ToTime) 
                return false;
            var sql = "insert into timetable (DayOfWeek, FromTime, ToTime,GroupId) values (@DayOfWeek, @FromTime, @ToTime,@GroupId)";
            await connection.ExecuteAsync(sql, timeTable);
            return true;
        }

        public async Task<bool> DeleteTimeTableAsync(int id)
        {
            using var connection = _datacontext.GetConnection();
            await connection.ExecuteAsync("delete from timetable where id=@id", new { id });
            return true;
        }

        public async Task<bool> UpdateTimeTableAsync(TimeTable timeTable)
        {
            using var connection = _datacontext.GetConnection();
            var sql = "update timetable set DayOfWeek=@DayOfWeek, FromTime=@FromTime, ToTime=@ToTime, GroupId=@GroupId where id=@Id";
            await connection.ExecuteAsync(sql, timeTable);
            return true;
        }
    }
}
