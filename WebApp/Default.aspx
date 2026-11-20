<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="WebApp._Default" %>

<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="utf-8" />
    <title>WebApp · Canciones PoliMusic</title>
    <style>
        body { font-family: "Segoe UI", Arial, sans-serif; margin: 32px; color: #1d2433; background: #f4f6fa; }
        h1 { margin: 0 0 4px; color: #23305e; }
        .sub { margin: 0 0 20px; color: #5f667a; }
        .grid { border-collapse: collapse; background: #fff; min-width: 640px; box-shadow: 0 1px 3px rgba(0,0,0,.1); }
        .grid th { background: #23305e; color: #fff; text-align: left; padding: 10px 14px; }
        .grid td { padding: 9px 14px; border-bottom: 1px solid #e3e7ef; }
        .grid tr:nth-child(even) td { background: #f8f9fc; }
        .error { color: #b42318; font-weight: 600; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <h1>PoliMusic · Listado de canciones</h1>
        <p class="sub">ASP.NET Web Forms (.NET Framework 4.8) consultando la tabla TBL_SONG</p>
        <asp:GridView ID="gvCanciones" runat="server" CssClass="grid" GridLines="None" />
        <p><asp:Label ID="lblInfo" runat="server" /></p>
    </form>
</body>
</html>
