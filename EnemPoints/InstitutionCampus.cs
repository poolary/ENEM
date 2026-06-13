using ENEM.EnemPoints;
using System.Text.Json.Serialization;

namespace ENEM.EnemPoints
{
    public class Campus
    {
        public Campus() { }

        public int Id { get; init; }
        public string NameCampus { get; set; }
        public States State { get; init; }
        public string City { get; init; }

        public int InstitutionId { get; init; }

        public string CampusMapLink { get; set; }

        public Institution Institution { get; set; }
        public List<Course> Courses { get; set; } = new();
    }

    public class DtoInstitutionCampus
    {
        public string nameCampus { get; set; }
        public string instituteName { get; init; }

        public string state { get; init; }
        public string city { get; init; }

        public string campusMapLink { get; set; }

        [JsonIgnore]
        public int institutionId { get; init; }
    }
}