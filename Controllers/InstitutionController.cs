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
        public async Task<IActionResult> RegisterUniversity(DtoInstitution dto)
        {
            var institution = new Institution
            {
                InstitutionName = dto.institutionName,
                Acronym = dto.acronym.ToUpper().Trim(),
                Description = dto.description,
                WebSite = dto.webSite,
                InstitutionType = dto.institutionType
            };

            _context.Institutions.Add(institution);
            await _context.SaveChangesAsync();

            return Ok(institution);
        }
        [HttpGet("name/{name}")]
        public async Task<IActionResult> GetInstitutionByName(string Name) 
        {
            var wait = await _context.Institutions.AnyAsync(i => i.InstitutionName == Name);

            return Ok(wait);
        }
        [HttpGet("acronym/{acronym}")]
        public async Task<IActionResult> GetInstitutionByAcronim(string Acronym)
        {
            var wait = await _context.Institutions.FirstOrDefaultAsync(i => i.Acronym.ToUpper().Trim() == Acronym.ToUpper().Trim());

            return Ok(wait);
        }
        [HttpGet("get-All")]
        public async Task<IActionResult> GetAllInstitucions()
        {
            return Ok(await _context.Institutions.ToListAsync());
        }
    }
}