using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace ExamenfinalUH_AshleyH.CapaDatos
{
    public class ClsConexion
    {
       
        public static SqlConnection ObtenerConexion()
        {
            return new SqlConnection("Server=STEPHANIE\\SQLEXPRESS;Database=examenfinaluh_ashley;Trusted_Connection=True;");
        }
    }

}
