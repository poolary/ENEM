using ENEM.EnemPoints;
using Microsoft.VisualBasic;

public enum CourseModality
{
    Presencial,
    EAD,
    Hibrido
}

public enum Formation
{
    Bacharelado,
    Licenciatura,
    Tecnologo
}

public enum Shift
{
    Matutino,
    Vespertino,
    Noturno,
    Integral
}
public class Course
{
    public Course() { }

    public int Id { get; init; }
    public string NameCourse { get; set; }

    public CourseModality Modality { get; set; }

    public int CampusId { get; init; }
    public Campus Campus { get; init; }

    //public decimal? TuitionFee { get; set; }

    public int InstitutionId { get; init; }

    public Shift Shift { get; set; }

    public int DurationSemesters { get; set; }

    public Formation FormationType { get; set; }

    public int WeightLanguage { get; init; }
    public int WeightMathematic { get; init; }
    public int WeightHumanities { get; init; }
    public int WeightNaturalSciences { get; init; }
    public int WeightWriting { get; init; }

    public double CutoffScore { get; set; }
    public int YearReference { get; set; }
}

public class DtoInstitutionsCourse
{
    public string nameCourse { get; set; }

    public CourseModality modality { get; set; }

    public Shift shift { get; set; }

    public int durationSemesters { get; set; }

    public string campusName { get; set; }

    public Formation formationType { get; set; }

    public int weightLanguage { get; init; }
    public int weightMathematic { get; init; }
    public int weightHumanities { get; init; }
    public int weightNaturalSciences { get; init; }
    public int weightWriting { get; init; }

    public double cutoffScore { get; set; }
    public int yearReference { get; set; }
}