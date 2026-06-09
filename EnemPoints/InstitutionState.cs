using ENEM.EnemPoints;

namespace ENEM.EnemPoints
{
        public enum Regions
        {
            Norte,
            Nordeste,
            CentroOeste,
            Sudeste,
            Sul
        }
        public class States
        {
            public int Id { get; set; }
            public string StateName { get; set; }
            public string Acronym { get; set; }

            public Regions Region { get; set; }
            public List<Institution> Institutions { get; set; } = new();
        }
        public class DtoState
        {
            public string stateName { get; set; }

            public string acronym { get; set; }

            public Regions region { get; set; }
        }
}

