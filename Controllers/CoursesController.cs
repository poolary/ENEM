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
    //[Route("api/[controller]")]
    public class CourseController(EnemDbContext context) : ControllerBase
    {
        private readonly EnemDbContext _context = context;

        [EndpointSummary("Cadastrar novo curso")]
        [EndpointDescription
        ( "Modalidade do curso: 0 = Presencial, 1 = EAD, 2 = Híbrido. " + 
          "Tipo de formação: 0 = Bacharelado, 1 = Licenciatura, 2 = Tecnólogo. " + 
          "Turno do curso: 0 = Matutino, 1 = Vespertino, 2 = Noturno, 3 = Integral." 
        )]
        [HttpPost]
        public async Task<IActionResult> RegisterCourse(DtoInstitutionsCourse dto)
        {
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
                YearReference = dto.yearReference
            };

            return Ok(course);
        }

    }
}
