<%@ Page Title="Song" Async="true" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Song.aspx.cs" Inherits="WebAppPoliMusicV4.Song" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
    <link href="<%= ResolveUrl("~/Content/Song.css") %>" rel="stylesheet" />
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <header class="song-hero">
        <span class="song-badge">REST + SOAP + XML</span>
        <h1>Canciones</h1>
        <p class="song-subtitle">Datos obtenidos desde la Web API REST <code>WebApiPoliMusicRestXMLV4</code> y desde el WebService SOAP <code>WebServiceSong.asmx</code>.</p>
        <p class="song-user">PoliMusic · <strong>KevinLlugcha</strong></p>
    </header>

    <asp:Literal ID="litError" runat="server" />

    <section class="song-panel">
        <div class="panel-heading">
            <h2>1. GridView REST + XML</h2>
            <span class="panel-hint">Método GET · WebApiPoliMusicRestXMLV4</span>
        </div>
        <div class="table-wrap">
            <asp:GridView ID="gridViewSongRestXml" runat="server"
                CssClass="table poly-table"
                GridLines="None"
                EmptyDataText="No hay canciones en la biblioteca.">
            </asp:GridView>
        </div>
    </section>

    <section class="song-panel">
        <div class="panel-heading">
            <h2>2. GridView simple SOAP</h2>
            <span class="panel-hint">AutoGenerateColumns = True · método Read()</span>
        </div>
        <div class="table-wrap">
            <asp:GridView ID="gridViewSong" runat="server"
                CssClass="table poly-table"
                GridLines="None"
                EmptyDataText="No hay canciones en la biblioteca.">
            </asp:GridView>
        </div>
    </section>

    <section class="song-panel">
        <div class="panel-heading">
            <h2>3. GridView con reproductor SOAP</h2>
            <span class="panel-hint">Método ReadDataSet() · audio HTML5</span>
        </div>
        <div class="table-wrap">
            <asp:GridView ID="gridViewSong1" runat="server"
                AutoGenerateColumns="False"
                DataKeyNames="ID_SONG"
                CssClass="table poly-table"
                GridLines="None"
                EmptyDataText="No hay canciones en la biblioteca.">
                <Columns>
                    <asp:TemplateField HeaderText="Id" HeaderStyle-HorizontalAlign="Left">
                        <ItemTemplate>
                            <asp:Label ID="lblId" runat="server" Text='<%# Bind("ID_SONG") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Song Name" HeaderStyle-HorizontalAlign="Left">
                        <ItemTemplate>
                            <asp:Label ID="lblName" runat="server" Text='<%# Bind("SONG_NAME") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Song File" HeaderStyle-HorizontalAlign="Left">
                        <ItemTemplate>
                            <audio id="mp3PlayerHtml5" runat="server" controls="controls"
                                preload="none"
                                src='<%# ResolveUrl(Eval("SONG_PATH").ToString()) %>'>
                                Your browser does not support the <code>audio</code> element.
                            </audio>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </section>

    <script>
        (function () {
            var players = [].slice.call(document.querySelectorAll('audio'));
            players.forEach(function (player) {
                player.addEventListener('play', function () {
                    players.forEach(function (other) {
                        if (other !== player) {
                            other.pause();
                        }
                    });
                });
            });
        })();
    </script>
</asp:Content>
