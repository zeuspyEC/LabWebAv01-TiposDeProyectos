# LabWebAv01 – Creación de diferentes tipos de proyectos

Aplicaciones Web Avanzadas · EPN – FIS · GR2SW · Erick Costa

Solución `TestAppDatabase.sln` con tres tipos de proyecto que leen la misma tabla `TBL_SONG` de la base `BDD_PoliMusic` en SQL Server:

| Proyecto | Tipo | Framework | Conexión |
|---|---|---|---|
| `ConsoleApp` | Aplicación de consola | .NET 10 (`Microsoft.Data.SqlClient`) | TCP `localhost,1433`, login `usr_polimusic` |
| `DesktopApp` | Windows Forms con `DataGridView` | .NET 10 (Windows) | Autenticación de Windows |
| `WebApp` | ASP.NET Web Forms con `GridView` | .NET Framework 4.8 | Login `usr_polimusic`, IIS Express puerto 51481 |

## Base de datos

`BaseDatos/BDD_PoliMusic.sql` es el script del curso con dos ajustes:

- `SET DATEFORMAT ymd` al inicio. En una instancia con idioma español (formato `dmy`) las fechas `'2024-12-31'` del script fallan con el error 242 y luego fallan las claves foráneas en cascada.
- Archivo guardado en UTF-8 para conservar tildes.

`BaseDatos/UsuarioPropio.sql` agrega el usuario administrador `Erick.Costa` con la contraseña en SHA1.

## Requisitos

1. SQL Server con autenticación mixta y **TCP/IP habilitado en el puerto 1433** (Configuration Manager → Protocolos de MSSQLSERVER → TCP/IP → Habilitar, y reiniciar el servicio).
2. Ejecutar los dos scripts de `BaseDatos` en SSMS.
3. Visual Studio 2026 con las cargas *Desarrollo de escritorio de .NET* y *ASP.NET y desarrollo web*, incluido el componente *Plantillas de proyecto y de elemento de .NET Framework*.

## Ejecución

```powershell
# Consola (la cadena de conexión se puede pasar como argumento)
cd ConsoleApp; dotnet run

# Escritorio
cd DesktopApp; dotnet run
```

`WebApp` se ejecuta desde Visual Studio con IIS Express (`http://localhost:51481/`).

Comprobar el puerto antes de ejecutar:

```powershell
Test-NetConnection localhost -Port 1433
```

## Licencia

[MIT](LICENSE) © 2026 zeuspyEC. Trabajo individual de la asignatura Aplicaciones Web Avanzadas (EPN): el código propio es MIT. El código que generan las plantillas de Visual Studio y los paquetes NuGet (`Microsoft.Data.SqlClient`) conservan sus licencias.
