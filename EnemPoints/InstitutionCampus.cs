using ENEM.EnemPoints;
using System.Text.Json.Serialization;

namespace ENEM.EnemPoints
{
    public class Campus
    {
        public Campus() { }

        public int Id { get; set; }
        public string NameCampus { get; set; }
        public States State { get; set; }
        public string City { get; set; }

        public int InstitutionId { get; set; }

        public string CampusMapLink { get; set; }

        public Institution Institution { get; set; }
        public List<Course> Courses { get; set; } = new();
    }

    public class DtoInstitutionCampus
    {
        public string nameCampus { get; set; }

        public string state { get; set; }
        public string city { get; set; }

        public string campusMapLink { get; set; }

        [JsonIgnore]
        public int institutionId { get; set; }
    }
}