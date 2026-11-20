using Microsoft.Data.SqlClient;

// Standard Security por TCP/IP al puerto 1433 (ver https://www.connectionstrings.com/sql-server/).
// Se puede pasar otra cadena como primer argumento: dotnet run -- "Data Source=...;"
var connectionString = args.Length > 0
    ? args[0]
    : "Data Source=localhost,1433;Initial Catalog=BDD_PoliMusic;User ID=usr_polimusic;Password=Politecnica1;Encrypt=True;TrustServerCertificate=True;";

Console.WriteLine("Listado de canciones (TBL_SONG) - BDD_PoliMusic");
Console.WriteLine(new string('-', 70));

try
{
    await using var connection = new SqlConnection(connectionString);
    await connection.OpenAsync();
    Console.WriteLine($"Conectado a {connection.DataSource} (SQL Server {connection.ServerVersion})");
    Console.WriteLine();

    await using var command = connection.CreateCommand();
    command.CommandText = "SELECT * FROM TBL_SONG";
    await using var reader = await command.ExecuteReaderAsync();

    // Cabeceras
    for (int i = 0; i < reader.FieldCount; i++)
    {
        Console.Write(reader.GetName(i));
        if (i < reader.FieldCount - 1) Console.Write('\t');
    }
    Console.WriteLine();

    // Filas
    while (await reader.ReadAsync())
    {
        for (int i = 0; i < reader.FieldCount; i++)
        {
            var value = reader.IsDBNull(i) ? "NULL" : reader.GetValue(i).ToString();
            Console.Write(value);
            if (i < reader.FieldCount - 1) Console.Write('\t');
        }
        Console.WriteLine();
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
    return 1;
}

return 0;
