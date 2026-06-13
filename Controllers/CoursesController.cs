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
    [Tags("Cursos")]
    [Route("/v1/course")]
    public class CourseController(EnemDbContext context) : ControllerBase
    {
        private readonly EnemDbContext _context = context;

        [EndpointSummary("Cadastrar novo curso")]
        [EndpointDescription
        ("Modalidade do curso: 0 = Presencial, 1 = EAD, 2 = Híbrido. " +
          "Tipo de formação: 0 = Bacharelado, 1 = Licenciatura, 2 = Tecnólogo. " +
          "Turno do curso: 0 = Matutino, 1 = Vespertino, 2 = Noturno, 3 = Integral."
        )]
        [HttpPost]
        public async ValueTask<IActionResult> RegisterCourse(DtoInstitutionsCourse dto)
        {
            //Busca para ver se existe no DB e se é compativel com o nome inserido no DTO
            var Campus = await _context.Campus.FirstOrDefaultAsync(camp => camp.NameCampus == dto.campusName);

            if (Campus == null)
                return Problem(title: "Insira dados válidos.", detail: "Campus escrito errado", statusCode: 404);

            if (string.IsNullOrEmpty(dto.nameCourse))
                return BadRequest("Insira um nome válido para o curso");

            if (dto.durationSemesters <= 0)
                return BadRequest("A duração deve ser maior que zero.");

            if (dto.cutoffScore < 0 || dto.cutoffScore > 1000)
                return BadRequest("Nota de corte inválida.");

            if (dto.yearReference < 2009 || dto.yearReference > DateTime.Now.Year)
                return BadRequest("Ano de referência inválido.");

            if (dto.weightLanguage < 1 ||
                dto.weightMathematic < 1 ||
                dto.weightHumanities < 1 ||
                dto.weightNaturalSciences < 1 ||
                dto.weightWriting < 1)
            {
                return BadRequest("Os pesos não podem ser menores que 1.");
            }

            if (!Enum.IsDefined(dto.modality))
                return BadRequest("Modalidade inválida.");

            if (!Enum.IsDefined(dto.shift))
                return BadRequest("Turno inválido.");

            if (!Enum.IsDefined(dto.formationType))
                return BadRequest("Tipo de formação inválido.");

            var course = new Course
            {
                NameCourse = dto.nameCourse,
                DurationSemesters = dto.durationSemesters,
                Modality = dto.modality,
                CutoffScore = dto.cutoffScore,
                Shift = dto.shift,
                FormationType = dto.formationType,
                WeightHumanities = dto.weightHumanities,
                WeightLanguage = dto.weightLanguage,
                WeightMathematic = dto.weightMathematic,
                WeightNaturalSciences = dto.weightNaturalSciences,
                WeightWriting = dto.weightWriting,
                YearReference = dto.yearReference,
                CampusId = Campus.Id,
                InstitutionId = Campus.InstitutionId,
                Campus = Campus
            };

            _context.Courses.Add(course);
            await _context.SaveChangesAsync();

            return Ok(new {message = $"{course.NameCourse}, {course.InstitutionId}, {course.Campus}" });
        }
    }
}
