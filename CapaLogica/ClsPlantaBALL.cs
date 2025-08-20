using ExamenfinalUH_AshleyH.CapaDatos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace ExamenfinalUH_AshleyH.CapaLogica
{
    public class ClsPlantaBALL
    {
        private ClsPlantasDAL dal = new ClsPlantasDAL();

        public void AgregarPlanta(string nombre, string descripcion, decimal precio, int categoriaId)
        {
            dal.InsertPlanta(nombre, descripcion, precio, categoriaId);
        }

        public void ModificarPlanta(int id, string nombre, string descripcion, decimal precio, int categoriaId)
        {
            dal.UpdatePlanta(id, nombre, descripcion, precio, categoriaId);
        }

        public void EliminarPlanta(int id)
        {
            dal.DeletePlanta(id);
        }

        public DataTable ConsultarPlantasPorCategoria(int categoriaId)
        {
            return dal.GetPlantasPorCategoria(categoriaId);
        }

        public DataTable ObtenerReporte()
        {
            return dal.ReportPlantasPorCategoria();
        }
    }
}
