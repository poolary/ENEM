using ENEM.EnemPoints;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Text;
using ENEM.Database;
using Microsoft.EntityFrameworkCore;

namespace ENEM.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class ApiController(EnemDbContext context) : ControllerBase
    {
        private readonly EnemDbContext _context = context;

        [HttpPost("Set a New University")]
        public async Task<IActionResult> SetIUniversities([FromBody] Universities universities)
        {
            _context.Universities.Add(universities);
            //var university = await _context.Universities.Include(u => u.Campuses).ToListAsync();

            var result = await _context.SaveChangesAsync();

            return Ok(new { message = $"Tá certo. {universities.UniversityName}, {universities.Id}, {universities.Description}" });
        }

        [HttpPost]
        public async Task<IActionResult> SetCampus([FromBody] DtoUniversityCampus dto)
        {
            var setCampus = await _context.Campus.
            var setIdCampus = new Campus() 
            {
                UniversityId == 
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetUniversityByName(string name)
        {
            return null;         
        }
    }
} 
