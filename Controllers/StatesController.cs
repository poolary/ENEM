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
        public async ValueTask<IActionResult> RegisterState(DtoState dto)
        {
            var existes = await _context.States.AnyAsync(ex => ex.StateName.ToLower().Trim() == dto.stateName.ToLower().Trim());
            if (existes)
            {
                return Conflict("Esse estado já tá cadastrado");
            }
            var acronymExists = await _context.States.AnyAsync(ex => ex.Acronym.ToUpper().Trim() == dto.acronym.ToUpper().Trim());
            if (acronymExists)
            {
                return Conflict("Essa sigla já está cadastrada.");
            }
            if (!Enum.IsDefined(dto.region))
                return BadRequest("Região inválida.");

            var States = new States
            {
                StateName = dto.stateName,
                Acronym = dto.acronym,
                Region = dto.region
            };


            _context.States.Add(States);
            await _context.SaveChangesAsync();

            return Ok(States);
        }
    }
}
