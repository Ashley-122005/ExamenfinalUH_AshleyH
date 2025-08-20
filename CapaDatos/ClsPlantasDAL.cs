using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace ExamenfinalUH_AshleyH.CapaDatos
{
    public class ClsPlantasDAL
    {
        public void InsertPlanta(string nombre, string descripcion, decimal precio, int categoriaId)
        {
            using (SqlConnection con = ClsConexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_InsertPlanta", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@NombrePlanta", nombre);
                cmd.Parameters.AddWithValue("@Descripcion", descripcion);
                cmd.Parameters.AddWithValue("@Precio", precio);
                cmd.Parameters.AddWithValue("@CategoriaId", categoriaId);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdatePlanta(int id, string nombre, string descripcion, decimal precio, int categoriaId)
        {
            using (SqlConnection con = ClsConexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_UpdatePlanta", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.Parameters.AddWithValue("@NombrePlanta", nombre);
                cmd.Parameters.AddWithValue("@Descripcion", descripcion);
                cmd.Parameters.AddWithValue("@Precio", precio);
                cmd.Parameters.AddWithValue("@CategoriaId", categoriaId);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeletePlanta(int id)
        {
            using (SqlConnection con = ClsConexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_DeletePlanta", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", id);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public DataTable GetPlantasPorCategoria(int categoriaId)
        {
            using (SqlConnection con = ClsConexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_GetPlantasPorCategoria", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CategoriaId", categoriaId);
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        public DataTable ReportPlantasPorCategoria()
        {
            using (SqlConnection con = ClsConexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_ReportPlantasPorCategoria", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
}