using System;
using Domain.Models;

namespace Infrastructure.Interfaces
{
    public interface ITimeTable
    {
        Task<List<TimeTable>> GetTimeTableAsync();
        Task<bool> AddTimeTableAsync(TimeTable timeTable);
        Task<bool> DeleteTimeTableAsync(int id);
        Task<bool> UpdateTimeTableAsync(TimeTable timeTable);
    }
}
