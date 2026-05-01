using Supabase;
using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace PruebaSupabase;

public class ConectorSupabase
{
    private Supabase.Client _supabase;


    public ConectorSupabase()
    {
        // Configuración
        var url = "";  // Tu URL de Supabase
        var key = "";                       // Tu API Key

        var options = new SupabaseOptions
        {
            AutoConnectRealtime = true
        };

        // Inicializar cliente
        _supabase = new Supabase.Client(url, key, options);
        _supabase.InitializeAsync();
    }
    
    public async Task InsertarDato()
    {
        Console.WriteLine("\n➕ Insertando nuevo dato...");

        var nuevo = new Producto
        {
            Nombre = "Sal",
            Codigo = "p1",
            Costo = 10.00M,
            PrecioVenta = 12.00M,
        };

        var response = await _supabase
            .From<Producto>()
            .Insert(nuevo);

        Console.WriteLine($"✅ Insertado con ID: {response.Models[0].Id}");
    }
}

// ========== MODELO DE LA TABLA ==========
[Table("producto")]  // Nombre exacto de tu tabla en Supabase
public class Producto : BaseModel
{
    [PrimaryKey("id")]
    public int Id { get; set; }

    [Column("nombre")]
    public string Nombre { get; set; }

    [Column("codigo")]
    public string Codigo { get; set; }

    [Column("costo")]
    public decimal Costo { get; set; }

    [Column("precio_venta")]
    public decimal PrecioVenta { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }
}