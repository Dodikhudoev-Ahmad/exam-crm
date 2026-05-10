using System;
using Domain.Models;
using Infrastructure.Interfaces;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route(template: "api/groups")]
    public class StudentGroupController
    {
        private readonly StudentGroupService _studentGroupService = new StudentGroupService();
        [HttpPost("{groupId}/students/{studentId}")]
        public async Task<bool> Add(int groupId, int studentId)
        {
            return await _studentGroupService.AddStudentToGroupAsync(studentId, groupId);
        }

        [HttpDelete("{groupId}/students/{studentId}")]
        public async Task<bool> Remove(int groupId, int studentId)
        {
            return await _studentGroupService.RemoveStudentFromGroupAsync(studentId, groupId);
        }

        [HttpGet("{groupId}/students")]
        public async Task<List<StudentGroup>> GetStudents(int groupId)
        {
            return await _studentGroupService.GetStudentGroupsAsync(groupId);
        }
    }
}
