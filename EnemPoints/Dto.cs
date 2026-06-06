using System.Text.Json.Serialization;

namespace ENEM.EnemPoints
{
    public class DtoUniversitySet 
    {
        public string UniversityName { get; set; }
        public string Description { get; set; }
        public string Acronym { get; set; }
        public string WebSite { get; set; }
    }
    public class DtoUniversityCampus
    {
        public string CampusName {  get; set; }
        public string UniversityName { get; set; }
        public string State { get; set; }
        public string City { get; set; }
        public string CampusMapLink { get; set; }
        [JsonIgnore]public int IdOfUniversity { get; set; }
    }
}
