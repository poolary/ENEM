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
        public int Id { get; init; }
        public string StateName { get; set; }
        public string Acronym { get; set; }

        public Regions Region { get; init; }
        public List<Institution> Institutions { get; init; } = new();
    }

    public class DtoState
    {
        public string stateName { get; init; }

        public string acronym { get; set; }

        public Regions region { get; init; }
    }
}