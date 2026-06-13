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
    public class CampusController(EnemDbContext context) : ControllerBase
    {
        private readonly EnemDbContext _context = context;

        [HttpPost]
        [EndpointSummary("Cadastrar novo campus")]
        [EndpointDescription("O nome do instituto e do estado pode ser escrito por completo ou pelas suas siglas")]

        public async ValueTask<IActionResult> RegisterCampus(DtoInstitutionCampus dto)
        {
            //Busca o estado no DB
            var State = await _context.States.FirstOrDefaultAsync(stat => stat.StateName == dto.state || stat.Acronym.Trim().ToUpper() == dto.instituteName.Trim().ToUpper());
            //Busca a instituição no DB
            var Institute = await _context.Institutions.FirstOrDefaultAsync(inst => inst.InstitutionName == dto.instituteName || inst.Acronym == dto.instituteName);
            //Verificam se existem no DB
            var institution = await _context.Institutions.FirstOrDefaultAsync(i =>i.InstitutionName.ToLower().Trim() == dto.instituteName.ToLower().Trim() || i.Acronym.ToUpper().Trim() == dto.instituteName.ToUpper().Trim());
            var campusExists = await _context.Campus.AnyAsync(c => c.NameCampus.ToLower().Trim() == dto.nameCampus.ToLower().Trim() && c.InstitutionId == institution.Id);

            if (State == null)
                return NotFound("Estado não encontrado.");

            if (institution == null)
                return NotFound("Instituição não encontrada.");

            if (string.IsNullOrWhiteSpace(dto.nameCampus))
                return BadRequest("Nome do campus é obrigatório.");

            if (campusExists)
                return Conflict("Campus já cadastrado para esta instituição.");

            var Campus = new Campus
            {
                NameCampus = dto.nameCampus,
                City = dto.city,
                State = State,
                InstitutionId = Institute.Id,
                CampusMapLink = dto.campusMapLink,
                Institution = Institute
            };

            _context.Campus.Add(Campus);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                Campus.NameCampus,
                Campus.City,
                Campus.InstitutionId,
                Campus.State.StateName
            });
        }    
    }
}

