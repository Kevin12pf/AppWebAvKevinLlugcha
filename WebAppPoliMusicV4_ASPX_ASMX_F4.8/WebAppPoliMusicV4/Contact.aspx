<%@ Page Title="Contacto" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Contact.aspx.cs" Inherits="WebAppPoliMusicV4.Contact" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <main class="poly-simple" aria-labelledby="title">
        <h1 id="title"><%: Title %></h1>
        <address>
            <strong>Kevin Llugcha</strong><br />
            Ingeniería en Software<br />
            Aplicaciones Web Avanzadas
        </address>
        <address>
            <strong>Servicio Web:</strong> <code>http://localhost:52320/WebServiceSong.asmx</code>
        </address>
    </main>
</asp:Content>
