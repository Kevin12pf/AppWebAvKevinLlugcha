<%@ Page Language="C#" %>
<script runat="server">
    protected void Page_Load(object sender, EventArgs e)
    {
        Response.Redirect("~/WebServiceSong.asmx", false);
        Context.ApplicationInstance.CompleteRequest();
    }
</script>
<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="utf-8" />
    <title>WebServicePoliMusicV4</title>
</head>
<body>
    <p>Servicio Web SOAP de PoliMusic. <a href="WebServiceSong.asmx">Abrir WebServiceSong.asmx</a></p>
</body>
</html>
