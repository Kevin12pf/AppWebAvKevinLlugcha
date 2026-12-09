<%@ Page Title="Acerca de" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="About.aspx.cs" Inherits="WebAppPoliMusicV4.About" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <main class="poly-simple" aria-labelledby="title">
        <h1 id="title"><%: Title %></h1>
        <p>
            Este proyecto corresponde al laboratorio <strong>WebService con SOAP + XML</strong>.
            La lógica de negocio y el acceso a datos de PoliMusic se trasladaron a un servicio
            Web ASMX que puede ser consumido desde cualquier cliente.
        </p>
        <p>
            Proyecto proveedor: <code>WebServicePoliMusicV4</code>.<br />
            Proyecto consumidor: <code>WebAppPoliMusicV4</code>.
        </p>
    </main>
</asp:Content>
