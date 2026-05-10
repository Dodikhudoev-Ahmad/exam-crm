using System;
using Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using Infrastructure.Interfaces;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route(template: "api/groups")]
    public class GroupController
    {
        private readonly GroupService groupService = new GroupService();

        [HttpGet]
        public async Task<List<Group>> GetGroupsAsync()
        {
            return await groupService.GetGroupsAsync();
        }

        [HttpPost]
        public async Task<bool> AddGroupAsync(Group group)
        {
            return await groupService.AddGroupAsync(group);
        }

        [HttpPut(template: "{id}")]
        public async Task<bool> UpdateGroupAsync(Group group)
        {
            return await groupService.UpdateGroupAsync(group);
        }

        [HttpDelete(template: "{id}")]
        public async Task<bool> DeleteGroupAsync(int id)
        {
            return await groupService.DeleteGroupAsync(id);
        }

        [HttpGet(template: "{id}")]
        public async Task<Group?> GetGroupByIdAsync(int id)
        {
            return await groupService.GetGroupByIdAsync(id);
        }
    }
}