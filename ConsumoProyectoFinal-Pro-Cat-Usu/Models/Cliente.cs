namespace ConsumoProyectoFinal_Pro_Cat_Usu.Models
{
    public class Cliente
    {
        public int ClienteId { get; set; }
        public string? Nombre { get; set; }
        public string? Documento { get; set; }
        public string? Telefono { get; set; }
        public string? Direccion { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
        public bool Estado { get; set; } = true;
    }
}
