namespace GeoDataApiItalia.Models
{
    public class Comune
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Provincia { get; set; } = string.Empty;
        public string Regione { get; set; } = string.Empty;
        public string Cap { get; set; } = string.Empty;
        public int Popolazione { get; set; }
    }
}
