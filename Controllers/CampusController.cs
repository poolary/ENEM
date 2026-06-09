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
    [Tags("Campus")]
    [Route("/v1/campus")]
    //[Route("api/[controller]")]
    public class CampusController(EnemDbContext context) : ControllerBase
    {
        private readonly EnemDbContext _context = context;

        [HttpPost]
        [EndpointSummary("Cadastrar novo campus")]
        [EndpointDescription("New Campus")]

        public async Task<IActionResult> RegisterCampus(DtoInstitutionCampus dto)
        {
            var Institute = await _context.States.FirstOrDefaultAsync(d => d.StateName == dto.state);


            var Campus = new Campus
            {
                NameCampus = dto.nameCampus,
                City = dto.city,
                InstitutionId = dto.institutionId
            };
            return Ok(new {message = $"{Institute} e {Campus}"});
        }
    
        }
    }

