using System;

namespace Domain.Models
{
    public class TimeTable
    {
        public int Id {get;set;}
        public int DayOfWeek {get;set;}
        public TimeSpan FromTime {get;set;}
        public TimeSpan ToTime {get;set;}
        public DateTime CreatedAt {get;set;}
        public DateTime UpdatedAt {get;set;}
        public int GroupId { get; set; }
    }
}
