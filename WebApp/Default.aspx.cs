using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace WebApp
{
    public partial class _Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            // La cadena de conexión se lee de Web.config, no se escribe en el código
            string connectionString = ConfigurationManager.ConnectionStrings["PoliMusic"].ConnectionString;
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand("SELECT * FROM TBL_SONG", connection))
                {
                    connection.Open();
                    DataTable tabla = new DataTable();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        tabla.Load(reader);
                    }
                    gvCanciones.DataSource = tabla;
                    gvCanciones.DataBind();
                    lblInfo.Text = string.Format("{0} canciones · servidor {1} · SQL Server {2}",
                        tabla.Rows.Count, connection.DataSource, connection.ServerVersion);
                }
            }
            catch (SqlException ex)
            {
                lblInfo.CssClass = "error";
                lblInfo.Text = "Error de base de datos: " + Server.HtmlEncode(ex.Message);
            }
        }
    }
}
