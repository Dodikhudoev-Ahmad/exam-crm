using System;
using Domain.Models;
using Infrastructure.Interfaces;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;
namespace WebApi.Controllers
{
    [ApiController]
    [Route(template: "api/timetable")]
    public class TimeTableController
    {   
        private readonly TimeTableService _timetableservice = new TimeTableService();
        
        [HttpGet]
        public async Task<List<TimeTable>> GetTimeTableAsync()
        {
            return await _timetableservice.GetTimeTableAsync();
        }
        
        [HttpPost]
        public async Task<bool> AddTimeTableAsync(TimeTable timeTable)
        {
            return await _timetableservice.AddTimeTableAsync(timeTable);
        }
        
        [HttpDelete("{id}")]
        public async Task<bool> DeleteTimeTableAsync(int id)
        {
            return await _timetableservice.DeleteTimeTableAsync(id);
        }
        
        [HttpPut("{id}")]
        public async Task<bool> UpdateTimeTableAsync(TimeTable timeTable)
        {
            return await _timetableservice.UpdateTimeTableAsync(timeTable);
        }
    }
}
