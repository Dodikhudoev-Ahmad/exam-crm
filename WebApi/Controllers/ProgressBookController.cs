using System;
using Domain;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route(template:"api/progress")]
    public class ProgressBookController
    {
        private readonly ProgressBookService progressbookservice = new ProgressBookService();

        [HttpPost]
        public async Task<bool> AddProgressBookAsync(ProgressBook progressBook)
        {
            return await progressbookservice.AddProgressBookAsync(progressBook);
        }
        
        [HttpPut("{id}")]
        public async Task<bool> UpdateProgressBookAsync(ProgressBook progressBook)
        {
            return await progressbookservice.UpdateProgressBookAsync(progressBook);
        }

    }
}
