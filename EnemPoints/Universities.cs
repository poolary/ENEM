using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace ENEM.EnemPoints
{
    public enum UniversityType 
    {
        Federal,
        Municipal,
        Estadual,
        Privada
    }
    public class Universities
    {
        public Universities() { }

        public int Id { get; set; }
        public string UniversityName { get; set; }
        public string Description { get; set; }
        public string Acronym { get; set; } //Siglas
        public string WebSite { get; set; }
        [JsonIgnore] public UniversityType UniversityType { get; set; }
        [JsonIgnore] public List<Campus> Campuses { get; set; } = new();
    }

    public class Campus
    {
        public Campus() { }

        public int Id { get; set; }
        public string NameCampus { get; set; }
        public string State { get; set; }
        public string City { get; set; }

        [JsonIgnore] public int UniversityId { get; set; }

        public string CampusMapLink { get; set; }

        [JsonIgnore] public Universities University { get; set; }
        [JsonIgnore] public List<Course> Courses { get; set; } = new();
    }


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
    } //turno
    public class Course
    {
        public Course() { }

        public int Id { get; set; }
        public string NameCourse { get; set; }

        public CourseModality Modality { get; set; }

        public int CampusId { get; set; }
        public Campus Campus { get; set; }

        //public decimal? TuitionFee { get; set; } //Mensalidade 

        public int UniversityId { get; set; }

        public Shift Shift { get; set; }

        public int DurationSemesters { get; set; }

        public Formation FormationType { get; set; }

        public int WeightLanguage { get; set; }
        public int WeightMathematic { get; set; }
        public int WeightHumanities { get; set; }
        public int WeightNaturalSciences { get; set; }
        public int WeightWriting { get; set; }

        public int CutoffScore { get; set; }
        public int YearReference { get; set; }

    }
}
