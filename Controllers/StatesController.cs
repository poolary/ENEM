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

    [Tags("Estados")]
    [Route("/v1/states")]
    //[Route("api/[controller]")]
    public class StatesController(EnemDbContext context) : ControllerBase
    {
        private readonly EnemDbContext _context = context;

        [EndpointSummary("Cadastrar novo estado")]
        [EndpointDescription("Região: 0 - Norte, 1 - Nordeste, 2 - Centro-Oeste, 3 - Sudeste, 4 - Sul")]
        [HttpPost]
        public async Task<IActionResult> RegisterState(DtoState dto)
        {
            var States = new States
            {
                StateName = dto.stateName,
                Acronym = dto.acronym,
                Region = dto.region
            };


            //_context.States.Add(States);
            //await _context.SaveChangesAsync();

            return Ok(States);
        }
    }
}
