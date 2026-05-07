namespace GeoDataApiItalia.Models
{
    public class Comune
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Provincia { get; set; }
        public string Regione { get; set; }
        public string Cap { get; set; }
        public int Popolazione { get; set; }
    }
}
