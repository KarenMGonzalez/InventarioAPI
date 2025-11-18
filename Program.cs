// Encabezados de using
using InventarioAPI.Models;
using ElectronNET.API;
using ElectronNET.API.Entities;     


var builder = WebApplication.CreateBuilder(args);

// 🚨 Necesario para que Electron esté ACTIVO
builder.WebHost.UseElectron(args);

var app = builder.Build();


// --- PRODUCTOS EDITABLES ---
List<Producto> productos = new()
{
    new Producto { Id = 1, Nombre = "Banana", Categoria = "Fruta", TipoVenta = "Kilo", Precio = 800.00m },
    new Producto { Id = 2, Nombre = "Manzana", Categoria = "Fruta", TipoVenta = "Kilo", Precio = 1000.00m },
    new Producto { Id = 3, Nombre = "Tomate", Categoria = "Verdura", TipoVenta = "Kilo", Precio = 900.00m }
};


// --- ENDPOINTS CRUD ---

// Obtener todos
app.MapGet("/productos", () => productos);

// Crear nuevo producto
app.MapPost("/productos", (Producto nuevo) =>
{
    nuevo.Id = productos.Count + 1;
    productos.Add(nuevo);
    return Results.Created($"/productos/{nuevo.Id}", nuevo);
});

// Modificar producto
app.MapPut("/productos/{id}", (int id, Producto actualizado) =>
{
    var prod = productos.FirstOrDefault(p => p.Id == id);
    if (prod is null) return Results.NotFound();

    prod.Nombre = actualizado.Nombre;
    prod.Categoria = actualizado.Categoria;
    prod.TipoVenta = actualizado.TipoVenta;
    prod.Precio = actualizado.Precio;

    return Results.Ok(prod);
});

// Eliminar producto
app.MapDelete("/productos/{id}", (int id) =>
{
    var prod = productos.FirstOrDefault(p => p.Id == id);
    if (prod is null) return Results.NotFound();

    productos.Remove(prod);
    return Results.Ok();
});


// --- CALCULAR TOTAL DE LA CANASTA ---
app.MapPost("/calcular-total", (CalculoRequest data) =>
{
    var listaItems = new List<object>();
    decimal totalFinal = 0;

    foreach (var item in data.Items)
    {
        var producto = productos.FirstOrDefault(p => p.Id == item.Id);
        if (producto == null) continue;

        decimal subtotal = producto.Precio * item.Cantidad;
        totalFinal += subtotal;

        listaItems.Add(new
        {
            Producto = producto.Nombre,
            TipoVenta = producto.TipoVenta,
            Cantidad = item.Cantidad,
            PrecioUnitario = producto.Precio,
            Subtotal = subtotal
        });
    }

    decimal vuelto = data.Pago - totalFinal;

    return Results.Ok(new
    {
        Items = listaItems,
        Total = totalFinal,
        PagoCliente = data.Pago,
        Vuelto = vuelto
    });
});


// Para servir archivos estáticos desde wwwroot
app.UseDefaultFiles();
app.UseStaticFiles();


// Logs
Console.WriteLine("ELECTRON ACTIVO? => " + HybridSupport.IsElectronActive);
Console.WriteLine("WebRoot path (current dir): " + Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"));
Console.WriteLine("WebRoot exists? => " + Directory.Exists(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot")));
Console.WriteLine("Current directory: " + Directory.GetCurrentDirectory());


// Inicializar Electron
if (HybridSupport.IsElectronActive)
{
    _ = Task.Run(async () =>
    {
        var window = await Electron.WindowManager.CreateWindowAsync(new BrowserWindowOptions
        {
            Width = 1000,
            Height = 700,
            Title = "Verdulería App 🍎",
            Show = false
        });

        window.OnReadyToShow += () => window.Show();

        Electron.IpcMain.On("ping", async (args) =>
        {
            await window.WebContents.ExecuteJavaScriptAsync(
                "window.dispatchEvent(new CustomEvent('pong', { detail: 'Mensaje desde C#' }));"
            );
        });

        Electron.IpcMain.On("solicitud-calculo", async (args) =>
        {
            Console.WriteLine($"Recibido desde JS: {args}");

            await window.WebContents.ExecuteJavaScriptAsync(
                "window.dispatchEvent(new CustomEvent('respuesta-calculo', { detail: 'Resultado desde C#' }));"
            );
        });
    });
}

// Ejecutar la app
app.Run();


// ==========================
//       CLASES 
// ==========================

public class Producto
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public string Categoria { get; set; }
    public string TipoVenta { get; set; } // "Kilo" o "Unidad"
    public decimal Precio { get; set; }
}

public record ItemCarrito(int Id, decimal Cantidad);

public record CalculoRequest(List<ItemCarrito> Items, decimal Pago);






