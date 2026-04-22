namespace ConsumoProyectoFinal_Pro_Cat_Usu.Models
{
    public class DetalleVentaDTO
    {
        public int ProductoId { get; set; }
        public int Cantidad { get; set; }
        public decimal Precio { get; set; }
        public decimal SubTotal { get; set; }
    }

    public class CompraVentaDTO
    {
        public int ClienteId { get; set; }
        public decimal Total { get; set; }
        public string Origen { get; set; } = "Tienda";
        public string EstadoVenta { get; set; } = "Completado";
        public List<DetalleVentaDTO> Detalles { get; set; } = new List<DetalleVentaDTO>();
    }
}
