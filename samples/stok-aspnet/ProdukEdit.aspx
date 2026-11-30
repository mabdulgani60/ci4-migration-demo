<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="ProdukEdit.aspx.vb" Inherits="ProdukEdit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="body" runat="server">
    <h2><asp:Literal ID="litJudul" runat="server" /></h2>
    <div class="card">
        <asp:Label ID="lblError" runat="server" Visible="false" CssClass="alert err" style="display:block" />
        <label>Kode <asp:TextBox ID="txtKode" runat="server" MaxLength="20" /></label>
        <label>Nama <asp:TextBox ID="txtNama" runat="server" MaxLength="100" /></label>
        <label>Kategori <asp:TextBox ID="txtKategori" runat="server" MaxLength="50" /></label>
        <label>Harga <asp:TextBox ID="txtHarga" runat="server" Text="0" /></label>
        <label>Stok <asp:TextBox ID="txtStok" runat="server" Text="0" /></label>
        <p>
            <asp:Button ID="btnSimpan" runat="server" Text="Simpan" CssClass="btn" OnClick="btnSimpan_Click" />
            <asp:HyperLink runat="server" NavigateUrl="~/Produk.aspx" CssClass="btn alt">Batal</asp:HyperLink>
        </p>
    </div>
</asp:Content>
