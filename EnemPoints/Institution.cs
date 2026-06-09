using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace ENEM.EnemPoints
{
    public enum InstitutionType
    {
        Federal,
        Municipal,
        Estadual,
        Privada
    }

    public class Institution
    {
        public Institution() { }

        public int Id { get; set; }
        public string InstitutionName { get; set; }
        public string Description { get; set; }
        public string Acronym { get; set; }
        public string WebSite { get; set; }
        public InstitutionType InstitutionType { get; set; }

        public List<Campus> Campuses { get; set; } = new();
    }

    public class DtoInstitution
    {
        public string institutionName { get; set; }
        public string description { get; set; }
        public string acronym { get; set; }
        public string webSite { get; set; }

        public InstitutionType institutionType { get; set; }
    }
}