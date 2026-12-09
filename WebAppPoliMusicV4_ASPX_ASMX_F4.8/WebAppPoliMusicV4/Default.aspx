<%@ Page Title="Inicio" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="WebAppPoliMusicV4._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <main class="poly-simple">
        <div class="song-hero">
            <span class="song-badge">Laboratorio · WebService SOAP + XML</span>
            <h1>PoliMusic</h1>
            <p class="song-subtitle">
                Aplicación Web ASP.NET que consume un servicio Web SOAP (<code>ASMX</code>) para
                obtener las canciones almacenadas en SQL Server.
            </p>
            <p class="song-user">Desarrollado por <strong>Kevin Llugcha</strong></p>
        </div>

        <p>
            El backend expone las operaciones <code>Read</code>, <code>ReadDataSet</code>,
            <code>Create</code>, <code>Update</code> y <code>Delete</code> sobre la tabla
            <code>TBL_SONG</code>. El frontend las invoca mediante la referencia de servicio
            <code>ServiceReferenceSong</code>.
        </p>

        <a class="btn btn-danger" href="<%= ResolveUrl("~/Song.aspx") %>">Ver canciones</a>
    </main>
</asp:Content>
