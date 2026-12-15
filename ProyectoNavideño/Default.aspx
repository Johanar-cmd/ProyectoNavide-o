<%@ Page Title="Inicio" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="Default.aspx.cs"
    MaintainScrollPositionOnPostback="true"
    Inherits="ProyectoNavideño._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <main>

        <!-- PORTADA NAVIDEÑA -->

        <section class="portada-navidad">

            <div class="contenido-portada">

                <h1>Navidad en
                    <br />
                    miniatura
                </h1>

                <p>
                    Juguetes de ensueño para una Navidad inolvidable.
               
                </p>

                <a href="#juguetes" class="boton-juguetes">Ver juguetes →
                </a>

            </div>

        </section>
        <!-- SECCION DE JUGUETES -->


        <section id="juguetes" class="seccion-juguetes">

            <h2>Nuestros juguetes</h2>

            <asp:Label ID="lblEstado" runat="server"></asp:Label>

            <div class="contenedor-productos">

                <asp:Repeater ID="rptJuguetes" runat="server">

                    <ItemTemplate>

                        <div class="tarjeta-producto">

                            <!-- Imagen del juguete -->

                            <img src='Imagenes/Productos/<%#: Eval("Imagen") %>'
                                alt='<%#: Eval("Nombre") %>' />

                            <!-- Nombre del juguete -->

                            <h3>
                                <%#: Eval("Nombre") %>
                    </h3>

                            <!-- Descripcion -->

                            <p class="descripcion-producto">
                                <%#: Eval("Descripcion") %>
                            </p>

                            <!-- Precio -->

                            <p class="precio-producto">
                                ₡ <%#: Eval("Precio", "{0:N2}") %>
                            </p>

                            <!-- Existencias -->

                            <p class="existencias-producto">
                                Disponibles: <%#: Eval("Existencias") %>
                            </p>

                            <!-- Boton para agregar al carrito -->

                            <asp:Button
                                ID="btnAgregar"
                                runat="server"
                                Text="Agregar al carrito"
                                CssClass="boton-agregar"
                                CommandArgument='<%# Eval("IdJuguete") %>'
                                OnClick="btnAgregar_Click" />

                        </div>

                    </ItemTemplate>

                </asp:Repeater>

            </div>

        </section>

    </main>

</asp:Content>
