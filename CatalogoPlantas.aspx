<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CatalogoPlantas.aspx.cs" Inherits="ExamenfinalUH_AshleyH.CatalogoPlantas" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
    <link href ="estilo.css" rel="stylesheet"/>
</head>
<body>
    <form id="form1" runat="server">
       
            <h1/> Catalogo de plantas <h1/>
             <asp:GridView ID="gvPlantas" runat="server" AutoGenerateColumns="False" GridLines="Both" Width="600px">
    <Columns>
        <asp:BoundField HeaderText="Id" DataField="Id" />
        <asp:BoundField HeaderText="Nombre Planta" DataField="NombrePlanta" />
        <asp:BoundField HeaderText="Descripción" DataField="Descripcion" />
        <asp:BoundField HeaderText="Precio" DataField="Precio" DataFormatString="{0:C}" />
        <asp:BoundField HeaderText="Categoria Id" DataField="CategoriaId" />
    </Columns>
    <EmptyDataTemplate>
        <div style="text-align:center; color:gray;">No hay registros disponibles</div>
    </EmptyDataTemplate>
</asp:GridView>



<div style="margin-top:80px;">

    <asp:Label ID="lblNombre" runat="server" Text="Nombre de la planta:" />
    <br />
    <asp:TextBox ID="txtNombre" runat="server" Width="200px" />
    <br /><br />

    <asp:Label ID="lblDescripcion" runat="server" Text="Descripción:" />
    <br />
    <asp:TextBox ID="txtDescripcion" runat="server" Width="200px" />
    <br /><br />

    <asp:Label ID="lblPrecio" runat="server" Text="Precio:" />
    <br />
    <asp:TextBox ID="txtPrecio" runat="server" Width="200px" />
    <br /><br />

    <asp:Label ID="lblCategoria" runat="server" Text="Categoría:" />
    <br />
    <asp:DropDownList ID="ddlCategoria" runat="server" Width="200px" />
    <br /><br />

    <asp:Button ID="btnAgregar" runat="server" Text="Agregar" OnClick="btnAgregar_Click" CssClass="aspNetButton" />
    <asp:Button ID="btnActualizar" runat="server" Text="Actualizar" OnClick="btnActualizar_Click" CssClass="aspNetButton" />
    <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" OnClick="btnEliminar_Click" CssClass="aspNetButton" />
</div>
    </form>
</body>
</html>
