using InventarioPOS.Models;

namespace InventarioPOS.Services.Interfaces
{
    public interface IVentaService
    {
        List<Venta> GetVentas();
        Venta GetVentaById(int VentaId);
        bool InsertVenta(Venta venta);
        bool UpdateVenta(Venta venta);
        bool DeleteVenta(int VentaId);
        bool InsertVentaTransaccional(CompraVentaDTO compra);
    }
}
