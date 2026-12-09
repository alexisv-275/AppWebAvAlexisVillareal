<%@ Page Async="true" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Song.aspx.cs" Inherits="WebAppPoliMusicV4.Song" %>
<asp:Content ID="SongContent" ContentPlaceHolderID="MainContent" runat="server">
    <h1>Canciones</h1>
        <section>
        <h2>Catálogo REST + XML</h2>
        <asp:Label ID="restStatus" runat="server" CssClass="status" role="status" />
        <div class="table-wrap"><asp:GridView ID="gridViewSongRestXml" runat="server"
            UseAccessibleHeader="true" GridLines="None" EmptyDataText="No hay canciones registradas." /></div>
    </section>
    <p>Datos obtenidos del servicio SOAP + XML.</p>
    <asp:Label ID="status" runat="server" CssClass="status" role="status" />
    <section>
        <h2>Catálogo</h2>
        <div class="table-wrap"><asp:GridView ID="gridViewSong" runat="server" AutoGenerateColumns="true"
            UseAccessibleHeader="true" GridLines="None" EmptyDataText="No hay canciones registradas." /></div>
    </section>
    <section>
        <h2>Reproductores</h2>
        <div class="table-wrap"><asp:GridView ID="gridViewSong1" runat="server" AutoGenerateColumns="false"
            DataKeyNames="ID_SONG" UseAccessibleHeader="true" GridLines="None" EmptyDataText="No hay canciones registradas.">
            <Columns>
                <asp:BoundField HeaderText="Id" DataField="ID_SONG" />
                <asp:BoundField HeaderText="Song Name" DataField="SONG_NAME" />
                <asp:TemplateField HeaderText="Song File">
                    <ItemTemplate>
                        <audio controls preload="none" src='<%#: AudioUrl(Eval("SONG_PATH")) %>'
                            runat="server" visible='<%# AudioUrl(Eval("SONG_PATH")) != null %>'></audio>
                        <asp:Literal runat="server" Text="Archivo no disponible" Visible='<%# AudioUrl(Eval("SONG_PATH")) == null %>' />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView></div>
    </section>
</asp:Content>