namespace InventarioPOS.Models
{
    public class Venta
    {
        public int VentaId { get; set; }
        public DateTime Fecha { get; set; }
        public string NombreCliente { get; set; }
        public decimal Total { get; set; }

        // Para INSERT y UPDATE
        public int ClienteId { get; set; }
        public string Origen { get; set; } = "Tienda";
        public string EstadoVenta { get; set; } = "Completado";
    }
}
