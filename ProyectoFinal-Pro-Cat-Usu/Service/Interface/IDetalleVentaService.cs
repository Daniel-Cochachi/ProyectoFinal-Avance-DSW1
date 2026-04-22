using InventarioPOS.Models;

namespace InventarioPOS.Services.Interfaces
{
    public interface IDetalleVentaService
    {
        List<DetalleVenta> GetDetalleVentas();
        DetalleVenta GetDetalleVentaById(int DetalleVentaId);
        List<DetalleVenta> GetDetalleVentasByVentaId(int ventaId);
    }
}
