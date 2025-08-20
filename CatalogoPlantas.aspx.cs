using ExamenfinalUH_AshleyH.CapaLogica;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ExamenfinalUH_AshleyH
{
    public partial class CatalogoPlantas : System.Web.UI.Page
    {

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {


                CargarCategorias();
                
            }
        }

        private void CargarPlantas()
        {
            string conexion = "Data Source=STEPHANIE\\SQLEXPRESS;Initial Catalog=examenfinaluh_ashley;Integrated Security=True";

            using (SqlConnection con = new SqlConnection(conexion))
            {
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM Plantas", con))
                {
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();



                    if (dt.Rows.Count == 0)
                    {
                        dt.Columns.Add("Id", typeof(int));
                        dt.Columns.Add("NombrePlanta", typeof(string));
                        dt.Columns.Add("Descripcion", typeof(string));
                        dt.Columns.Add("Precio", typeof(decimal));
                        dt.Columns.Add("CategoriaId", typeof(int));
                    }

                    gvPlantas.DataSource = dt;
                    gvPlantas.DataBind();
                }
            }
        }

        private void CargarCategorias()
        {
            
            ddlCategoria.Items.Clear();
            ddlCategoria.Items.Add(new ListItem("Suculentas", "1"));
            ddlCategoria.Items.Add(new ListItem("Orquídeas", "2"));
            ddlCategoria.Items.Add(new ListItem("Cactus", "3"));
            ddlCategoria.Items.Add(new ListItem("Helechos", "4"));
            ddlCategoria.Items.Add(new ListItem("Arbol", "5"));
            ddlCategoria.Items.Add(new ListItem("Flores", "6"));
        }

        

        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            
            string nombre = txtNombre.Text;
            string descripcion = txtDescripcion.Text;
            decimal precio = decimal.Parse(txtPrecio.Text);
            int categoria = int.Parse(ddlCategoria.SelectedValue);



            CargarPlantas();
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            if (gvPlantas.SelectedRow != null)
            {
                int id = int.Parse(gvPlantas.SelectedRow.Cells[0].Text);
                string nombre = txtNombre.Text;
                string descripcion = txtDescripcion.Text;
                decimal precio = decimal.Parse(txtPrecio.Text);
                int categoria = int.Parse(ddlCategoria.SelectedValue);



                CargarPlantas();
            }
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            if (gvPlantas.SelectedRow != null)
            {
                int id = int.Parse(gvPlantas.SelectedRow.Cells[0].Text);


                CargarPlantas();
            }
        }

        protected void gvPlantas_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridViewRow row = gvPlantas.SelectedRow;
            if (row != null)
            {
                txtNombre.Text = row.Cells[1].Text;
                txtDescripcion.Text = row.Cells[2].Text;
                txtPrecio.Text = row.Cells[3].Text;
                ddlCategoria.SelectedValue = row.Cells[4].Text;
            }
        }


    }
}