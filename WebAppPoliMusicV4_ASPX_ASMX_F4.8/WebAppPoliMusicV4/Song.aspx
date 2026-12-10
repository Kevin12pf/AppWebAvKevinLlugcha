<%@ Page Title="Song" Async="true" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Song.aspx.cs" Inherits="WebAppPoliMusicV4.Song" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <asp:Literal ID="litError" runat="server" />

    <h2>Datos obtenidos de llamada a servicio REST + XML</h2>
    <asp:GridView ID="gridViewSongRestXml" runat="server"></asp:GridView>

    <hr />

    <h2>Datos obtenidos de llamada a servicio SOAP + XML</h2>
    <asp:GridView ID="gridViewSong" runat="server"></asp:GridView>

    <br />

    <asp:GridView ID="gridViewSong1" runat="server" AutoGenerateColumns="False" DataKeyNames="ID_SONG">
        <Columns>
            <asp:TemplateField HeaderText="Id">
                <ItemTemplate>
                    <asp:Label ID="lblId" runat="server" Text='<%# Bind("ID_SONG") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Song Name">
                <ItemTemplate>
                    <asp:Label ID="lblName" runat="server" Text='<%# Bind("SONG_NAME") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Song File">
                <ItemTemplate>
                    <audio controls="controls" preload="none" src='<%# ResolveUrl(Eval("SONG_PATH").ToString()) %>'>
                        Your browser does not support the <code>audio</code> element.
                    </audio>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
</asp:Content>
