<%@ Page Title="Registro de clientes" Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Registro.aspx.cs"
    Inherits="ProyectoNavideño.Registro" %>

<asp:Content ID="BodyContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <main>

        <!-- CONTENEDOR DEL REGISTRO -->

        <div class="contenedor-registro">

            <div class="formulario-registro">

                <h1>Registro de clientes</h1>

                <p>Complete sus datos para realizar sus compras.</p>

                <!-- CEDULA -->

                <div class="campo-registro">

                    <label>Cédula</label>

                    <asp:TextBox ID="txtCedula"
                        runat="server"
                        MaxLength="20"
                        placeholder="Ingrese su cédula">
                    </asp:TextBox>

                </div>

                <!-- NOMBRE -->

                <div class="campo-registro">

                    <label>Nombre</label>

                    <asp:TextBox ID="txtNombre"
                        runat="server"
                        MaxLength="50"
                        placeholder="Ingrese su nombre">
                    </asp:TextBox>

                </div>

                <!-- PRIMER APELLIDO -->

                <div class="campo-registro">

                    <label>Primer apellido</label>

                    <asp:TextBox ID="txtApellido1"
                        runat="server"
                        MaxLength="50"
                        placeholder="Ingrese su primer apellido">
                    </asp:TextBox>

                </div>

                <!-- SEGUNDO APELLIDO -->

                <div class="campo-registro">

                    <label>Segundo apellido (opcional)</label>

                    <asp:TextBox ID="txtApellido2"
                        runat="server"
                        MaxLength="50"
                        placeholder="Ingrese su segundo apellido">
                    </asp:TextBox>

                </div>

                <!-- TELEFONO -->

                <div class="campo-registro">

                    <label>Teléfono</label>

                    <asp:TextBox ID="txtTelefono"
                        runat="server"
                        MaxLength="20"
                        placeholder="Ingrese su teléfono">
                    </asp:TextBox>

                </div>

                <!-- CORREO ELECTRONICO -->

                <div class="campo-registro">

                    <label>Correo electrónico</label>

                    <asp:TextBox ID="txtCorreo"
                        runat="server"
                        MaxLength="100"
                        TextMode="Email"
                        placeholder="ejemplo@correo.com">
                    </asp:TextBox>

                </div>

                <!-- BOTONES -->

                <div class="botones-registro">

                    <asp:Button ID="btnRegistrar"
                        runat="server"
                        Text="Registrar"
                        CssClass="boton-registrar"
                        OnClick="btnRegistrar_Click" />

                    <asp:Button ID="btnLimpiar"
                        runat="server"
                        Text="Limpiar"
                        CssClass="boton-limpiar"
                        OnClick="btnLimpiar_Click"
                        CausesValidation="false"
                        formnovalidate="formnovalidate" />

                </div>

                <!-- MENSAJE DE RESULTADO -->

                <asp:Label ID="lblMensaje"
                    runat="server"
                    CssClass="mensaje-registro">
                </asp:Label>

            </div>

        </div>

    </main>

</asp:Content>
