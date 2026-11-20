using System.Data;
using Microsoft.Data.SqlClient;

namespace DesktopApp;

public partial class Form1 : Form
{
    // Trusted Connection: usa la cuenta de Windows con la que se ejecuta la aplicación
    private const string ConnectionString =
        "Data Source=localhost;Initial Catalog=BDD_PoliMusic;Integrated Security=True;TrustServerCertificate=True;";

    public Form1()
    {
        InitializeComponent();
    }

    private async void Form1_Load(object sender, EventArgs e) => await CargarCancionesAsync();

    private async void btnCargar_Click(object sender, EventArgs e) => await CargarCancionesAsync();

    private async Task CargarCancionesAsync()
    {
        btnCargar.Enabled = false;
        lblEstado.Text = "Consultando...";
        try
        {
            await using var connection = new SqlConnection(ConnectionString);
            await connection.OpenAsync();
            await using var command = new SqlCommand("SELECT * FROM TBL_SONG", connection);
            await using var reader = await command.ExecuteReaderAsync();

            var tabla = new DataTable();
            tabla.Load(reader);
            dgvCanciones.DataSource = tabla;
            lblEstado.Text = $"{tabla.Rows.Count} canciones · servidor {connection.DataSource} · SQL Server {connection.ServerVersion}";
        }
        catch (Exception ex)
        {
            lblEstado.Text = "Error de conexión";
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            btnCargar.Enabled = true;
        }
    }
}
