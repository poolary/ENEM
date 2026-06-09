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

    public int Id { get; set; }
    public string NameCourse { get; set; }

    public CourseModality Modality { get; set; }

    public int CampusId { get; set; }
    public Campus Campus { get; set; }

    //public decimal? TuitionFee { get; set; }

    public int InstitutionId { get; set; }

    public Shift Shift { get; set; }

    public int DurationSemesters { get; set; }

    public Formation FormationType { get; set; }

    public decimal WeightLanguage { get; set; }
    public decimal WeightMathematic { get; set; }
    public decimal WeightHumanities { get; set; }
    public decimal WeightNaturalSciences { get; set; }
    public decimal WeightWriting { get; set; }

    public decimal CutoffScore { get; set; }
    public int YearReference { get; set; }
}

public class DtoInstitutionsCourse
{
    public string nameCourse { get; set; }

    public CourseModality modality { get; set; }

    public Shift shift { get; set; }

    public int durationSemesters { get; set; }

    public Formation formationType { get; set; }

    public int weightLanguage { get; set; }
    public int weightMathematic { get; set; }
    public int weightHumanities { get; set; }
    public int weightNaturalSciences { get; set; }
    public int weightWriting { get; set; }

    public decimal cutoffScore { get; set; }
    public int yearReference { get; set; }
}