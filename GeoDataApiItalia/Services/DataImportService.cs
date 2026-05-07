using GeoDataApiItalia.Models;
using System.Text.Json;

namespace GeoDataApiItalia.Services
{
    public class DataImportService
    {
        private readonly AppDbContext _context;
        private readonly HttpClient _httpClient;

        public DataImportService(AppDbContext context, HttpClient httpClient)
        {
            _context = context;
            _httpClient = httpClient;
        }

        public async Task ImportaComuniAsync()
        {
            // Evitiamo di ricaricare tutto se il database è già popolato
            if (_context.Comuni.Any()) return;

            // URL del JSON pubblico aggiornato
            var url = "https://raw.githubusercontent.com/matteocontrini/comuni-json/master/comuni.json";

            try
            {
                var response = await _httpClient.GetStringAsync(url);
                var opzioni = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var datiRaw = JsonSerializer.Deserialize<List<ComuneIntermedio>>(response, opzioni);

                if (datiRaw != null)
                {
                    var comuni = datiRaw.Select(c => new Comune
                    {
                        Nome = c.Nome,
                        Provincia = c.Sigla,
                        // Gestione sicura della Regione (sia che arrivi come stringa che come oggetto)
                        Regione = c.Regione.ValueKind == JsonValueKind.Object
                                  ? c.Regione.GetProperty("nome").GetString() ?? "N/D"
                                  : c.Regione.ToString(),
                        Cap = c.Cap?.FirstOrDefault() ?? "00000",
                        Popolazione = 0
                    }).ToList();

                    _context.Comuni.AddRange(comuni);
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                // Se c'è un errore, lo scrive nella console di debug
                Console.WriteLine($"Errore durante l'importazione: {ex.Message}");
            }
        }

        // Classe di supporto con JsonElement per gestire la struttura variabile del JSON
        private class ComuneIntermedio
        {
            public string Nome { get; set; } = "";
            public string Sigla { get; set; } = "";
            public JsonElement Regione { get; set; }
            public List<string>? Cap { get; set; }
        }
    }
}
