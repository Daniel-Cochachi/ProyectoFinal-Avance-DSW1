using InventarioPOS.Models;
using InventarioPOS.Services.Interfaces;
using Microsoft.Data.SqlClient;

namespace InventarioPOS.Services
{
    public class DetalleVentaService : IDetalleVentaService
    {
        private readonly IConfiguration _configuration;

        public DetalleVentaService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // Retorna todos los detalles de venta
        public List<DetalleVenta> GetDetalleVentas()
        {
            List<DetalleVenta> lista = new List<DetalleVenta>();
            using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("con1")))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("usp_ListarDetalleVentas", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lista.Add(new DetalleVenta
                    {
                        DetalleVentaId = dr.GetInt32(0),
                        VentaId = dr.GetInt32(1),
                        NombreProducto = dr.GetString(2),
                        Cantidad = dr.GetInt32(3),
                        Precio = dr.GetDecimal(4),
                        SubTotal = dr.GetDecimal(5)
                    });
                }
                dr.Close();
            }
            return lista;
        }

        // Busca un detalle de venta por ID
        public DetalleVenta GetDetalleVentaById(int DetalleVentaId)
        {
            DetalleVenta detalle = new DetalleVenta();
            using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("con1")))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("usp_BuscarDetalleVenta", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@DetalleVentaId", DetalleVentaId);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    detalle.DetalleVentaId = dr.GetInt32(0);
                    detalle.VentaId = dr.GetInt32(1);
                    detalle.NombreProducto = dr.GetString(2);
                    detalle.Cantidad = dr.GetInt32(3);
                    detalle.Precio = dr.GetDecimal(4);
                    detalle.SubTotal = dr.GetDecimal(5);
                }
                dr.Close();
            }
            return detalle;
        }

        public List<DetalleVenta> GetDetalleVentasByVentaId(int ventaId)
        {
            List<DetalleVenta> lista = new List<DetalleVenta>();
            using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("con1")))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("usp_ListarDetallesPorVenta", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@VentaId", ventaId);
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lista.Add(new DetalleVenta
                    {
                        DetalleVentaId = dr.GetInt32(0),
                        VentaId = dr.GetInt32(1),
                        NombreProducto = dr.GetString(2),
                        Cantidad = dr.GetInt32(3),
                        Precio = dr.GetDecimal(4),
                        SubTotal = dr.GetDecimal(5)
                    });
                }
                dr.Close();
            }
            return lista;
        }
    }
}
