namespace InventarioAPI.Models
{
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
        public string Categoria { get; set; } = "";

        // Nuevo: tipo de venta
        public string TipoVenta { get; set; } = "Kilo";  // "Kilo" | "Unidad"

        public decimal Precio { get; set; }
        public decimal Stock { get; set; }    // Puede ser kg o unidades
    }
}

