namespace ConsumoProyectoFinal_Pro_Cat_Usu.Models
{
    public class Venta
    {
        public int VentaId { get; set; }
        public DateTime Fecha { get; set; } = DateTime.Now;
        public string? NombreCliente { get; set; }
        public decimal Total { get; set; }
        public int ClienteId { get; set; }
    }
}
