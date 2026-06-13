using ENEM.Database;
using ENEM.EnemPoints;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography.X509Certificates;

namespace ENEM.Controllers
{

    [ApiController]
    [Tags("Institutions")]
    [Route("/v1/institutions")]
    public class InstitutionController(EnemDbContext context) : ControllerBase
    {
        private readonly EnemDbContext _context = context;

        [EndpointSummary("Cadastrar novas instituições")]
        [EndpointDescription("Tipo: 0 - Federal, 1 - Municipal, 2 - Estadual, 3 - Privada")]
        [HttpPost]
        public async ValueTask<IActionResult> RegisterUniversity(DtoInstitution dto)
        {
            //Busca o estado no DB 
            var State = await _context.States.FirstOrDefaultAsync(s => s.StateName.ToLower().Trim() == dto.stateName.ToLower().Trim());

            if (string.IsNullOrWhiteSpace(dto.institutionName))
                return BadRequest("Nome da instituição é obrigatório.");

            if (string.IsNullOrWhiteSpace(dto.acronym))
                return BadRequest("Sigla da instituição é obrigatória.");

            if (State == null)
                return NotFound("Estado não encontrado.");

            //Verifica se existe no DB
            var institutionExists = await _context.Institutions
                .AnyAsync(i =>
                    i.InstitutionName.ToLower().Trim() == dto.institutionName.ToLower().Trim());

            if (institutionExists)
                return Conflict("Instituição já cadastrada.");

            var acronymExists = await _context.Institutions
                .AnyAsync(i =>
                    i.Acronym.ToUpper().Trim() == dto.acronym.ToUpper().Trim());

            if (acronymExists)
                return Conflict("Sigla já cadastrada.");


            var institution = new Institution
            {
                InstitutionName = dto.institutionName,
                Acronym = dto.acronym.ToUpper().Trim(),
                Description = dto.description,
                WebSite = dto.webSite,
                InstitutionType = dto.institutionType,
                StatesId = State.Id
            };

           _context.Institutions.Add(institution);
           await _context.SaveChangesAsync();

            return Ok(institution);
        }

        [HttpGet("name/{name}")]
        [EndpointSummary("Busque a faculdade pelo nome")]
        public async ValueTask<IActionResult> GetInstitutionByName(string name)
        {
            //var wait = await _context.Institutions.FirstOrDefaultAsync(i => i.InstitutionName.ToLower() == Name.ToLower());
            var wait = await _context.Institutions.FirstOrDefaultAsync(i => i.InstitutionName == name);

            return Ok(new {message=$"A {wait.InstitutionName}({wait.Acronym}) é uma instituição {wait.InstitutionType}."});
        }

        [HttpGet("acronym/{acronym}")]
        [EndpointSummary("Busque a faculdade pelas siglas")]

        public async ValueTask<IActionResult> GetInstitutionByAcronim(string Acronym)
        {
            var wait = await _context.Institutions.FirstOrDefaultAsync(i => i.Acronym.ToUpper().Trim() == Acronym.ToUpper().Trim());

            return Ok(wait.Acronym);
        }

        [HttpGet("get-All")]
        [EndpointSummary("Busque todas as faculdades registradas")]
        public async Task<IActionResult> GetAllInstitucions()
        {
            return Ok(await _context.Institutions.ToListAsync());
        }

        [HttpDelete("delete")]
        public Task<IActionResult> deleteOneInstitute() { return null; }
    }
}