using Microsoft.EntityFrameworkCore;
using GeoDataApiItalia;
using GeoDataApiItalia.Models;
using GeoDataApiItalia.Services;

// QUESTA È LA RIGA CHE MANCAVA O ERA NEL POSTO SBAGLIATO:
var builder = WebApplication.CreateBuilder(args);

// --- 1. REGISTRAZIONE SERVIZI ---
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configurazione Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=geodata.db"));

// Registrazione del servizio di importazione e del client HTTP
builder.Services.AddHttpClient<DataImportService>();

var app = builder.Build();

// --- 2. IMPORTAZIONE DATI (Solo all'avvio) ---
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var importer = services.GetRequiredService<DataImportService>();
        // Usiamo .Wait() qui per semplicità nel Program.cs se non vuoi usare top-level await
        importer.ImportaComuniAsync().GetAwaiter().GetResult();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Errore durante l'importazione: {ex.Message}");
    }
}

// --- 3. CONFIGURAZIONE PIPELINE HTTP ---
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();