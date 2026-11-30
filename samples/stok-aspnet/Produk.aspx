<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Produk.aspx.vb" Inherits="ProdukList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="body" runat="server">
    <h2>Data Produk</h2>
    <asp:Label ID="lblMsg" runat="server" Visible="false" />
    <div class="bar">
        <asp:HyperLink ID="lnkTambah" runat="server" NavigateUrl="~/ProdukEdit.aspx" CssClass="btn">Tambah</asp:HyperLink>
        <asp:TextBox ID="txtCari" runat="server" placeholder="Cari kode / nama / kategori" />
        <asp:Button ID="btnCari" runat="server" Text="Cari" CssClass="btn alt" OnClick="btnCari_Click" />
    </div>
    <asp:GridView ID="gv" runat="server" AutoGenerateColumns="false" DataKeyNames="Id"
        GridLines="None" EmptyDataText="Tidak ada data." OnRowCommand="gv_RowCommand">
        <Columns>
            <asp:BoundField DataField="Kode" HeaderText="Kode" />
            <asp:BoundField DataField="Nama" HeaderText="Nama" />
            <asp:BoundField DataField="Kategori" HeaderText="Kategori" />
            <asp:BoundField DataField="Harga" HeaderText="Harga" DataFormatString="{0:N0}" ItemStyle-CssClass="r" HeaderStyle-CssClass="r" />
            <asp:BoundField DataField="Stok" HeaderText="Stok" DataFormatString="{0:N0}" ItemStyle-CssClass="r" HeaderStyle-CssClass="r" />
            <asp:TemplateField>
                <ItemTemplate>
                    <asp:HyperLink runat="server" CssClass="btn alt" Text="Ubah"
                        NavigateUrl='<%# "~/ProdukEdit.aspx?id=" & CStr(Eval("Id")) %>' />
                    <asp:LinkButton runat="server" CssClass="btn del" Text="Hapus" CommandName="hapus"
                        CommandArgument='<%# Eval("Id") %>' Visible='<%# IsAdmin %>'
                        OnClientClick='<%# "return confirm(" & ConfirmText(Eval("Nama")) & ");" %>' />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
</asp:Content>
