using System;
using Microsoft.AspNetCore.Mvc;
using Domain.Models;
using Infrastructure.Interfaces;
using Infrastructure.Services;
namespace WebApi.Controllers
{
    [ApiController]
    [Route(template: "api/students")]
    public class StudentController
    {   
        private readonly StudentService _studentservice = new StudentService();
        
        [HttpGet]
        public async Task<List<Student>> GetStudentsAsync()
        {
            return await _studentservice.GetStudentsAsync();
        }
        [HttpPost]
        public async Task<bool> AddStudentAsync(Student student)
        {
            return await _studentservice.AddStudentAsync(student);
        }
        
        [HttpPut(template: "{id}")]
        public async Task<bool> UpdateGroupAsync(Student student)
        {
            return await _studentservice.UpdateStudentAsync(student);
        }
        
        [HttpDelete(template: "{id}")]
        public async Task<bool> DeleteStudentAsync(int id)
        {
            return await _studentservice.DeleteStudentAsync(id);
        }

        [HttpGet(template: "{id}")]
        public async Task<Student?> GetStudentByIdAsync(int id)
        {
            return await _studentservice.GetStudentByIdAsync(id);
        }
    }
}
