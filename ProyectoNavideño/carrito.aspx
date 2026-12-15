<%@ Page Title="Carrito de compras" Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Carrito.aspx.cs"
    Inherits="ProyectoNavideño.Carrito" %>

<asp:Content ID="BodyContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <main>

        <div class="contenedor-carrito">

            <h1>🛒 Carrito de compras</h1>

            <asp:Label ID="lblMensaje"
                runat="server">
            </asp:Label>

            <!-- TABLA DEL CARRITO -->

            <asp:GridView ID="gvCarrito"
                runat="server"
                AutoGenerateColumns="False"
                CssClass="tabla-carrito"
                GridLines="None"
                DataKeyNames="IdJuguete"
                OnRowDeleting="gvCarrito_RowDeleting">

                <Columns>

                    <asp:BoundField
                        DataField="Nombre"
                        HeaderText="Producto" />

                    <asp:BoundField
                        DataField="Precio"
                        HeaderText="Precio"
                        DataFormatString="₡ {0:N2}" />

                    <asp:BoundField
                        DataField="Cantidad"
                        HeaderText="Cantidad" />

                    <asp:BoundField
                        DataField="Subtotal"
                        HeaderText="Subtotal"
                        DataFormatString="₡ {0:N2}" />

                    <asp:CommandField
                        ShowDeleteButton="True"
                        DeleteText="Eliminar"
                        HeaderText="Acción" />

                </Columns>

            </asp:GridView>

            <!-- TOTAL -->

            <div class="total-carrito">

                <asp:Label ID="lblTotal"
                    runat="server">
                </asp:Label>

            </div>


            <!-- IDENTIFICACION DEL CLIENTE -->

            <div class="cliente-carrito">

                <h2>Datos del cliente</h2>

                <label>Cédula del cliente</label>

                <div class="buscar-cliente">

                    <asp:TextBox ID="txtCedula"
                        runat="server"
                        MaxLength="20"
                        placeholder="Ingrese su cédula">
        </asp:TextBox>

                    <asp:Button ID="btnBuscar"
                        runat="server"
                        Text="Buscar cliente"
                        CssClass="boton-buscar"
                        OnClick="btnBuscar_Click" />

                </div>

                <!-- RESULTADO DE LA BUSQUEDA -->

                <asp:Label ID="lblCliente"
                    runat="server"
                    CssClass="resultado-cliente">
    </asp:Label>

                <!-- ENLACE DE REGISTRO -->

                <p>
                    ¿Todavía no está registrado?

       

                    <a runat="server" href="~/Registro.aspx">Registrarse aquí
        </a>

                </p>

            </div>



            <!-- BOTONES -->

            <div class="botones-carrito">

                <a href="Default.aspx#juguetes"
                    class="boton-juguetes">Seguir comprando
    </a>

                <asp:Button ID="btnConfirmar"
                    runat="server"
                    Text="Confirmar compra"
                    CssClass="boton-confirmar"
                    OnClick="btnConfirmar_Click" />

                <asp:Button ID="btnVaciar"
                    runat="server"
                    Text="Vaciar carrito"
                    CssClass="boton-limpiar"
                    OnClick="btnVaciar_Click" />

            </div>

            <!-- RESULTADO DE LA VENTA -->

            <asp:Label ID="lblVenta"
                runat="server"
                CssClass="mensaje-registro">
</asp:Label>

        </div>

    </main>

</asp:Content>
