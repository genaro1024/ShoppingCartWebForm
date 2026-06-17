<%@ Page Title="Finalizar compra" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Checkout.aspx.cs" Inherits="ShoppingCartWebForm.Checkout" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <section class="container page-section">
        <asp:Panel ID="pnlCarritoVacio" runat="server" CssClass="empty-state">
            <h1>No hay productos para comprar</h1>
            <p>Vuelve al catalogo y agrega al menos un producto antes de finalizar.</p>
            <a class="btn btn-primary btn-lg" href="<%= ResolveUrl("~/Default.aspx") %>">Ver productos</a>
        </asp:Panel>

        <asp:Panel ID="pnlCheckout" runat="server" Visible="false">
            <div class="section-heading">
                <div>
                    <p class="section-label text-teal">Checkout</p>
                    <h1>Datos de entrega</h1>
                </div>
                <a class="btn btn-outline-dark" href="<%= ResolveUrl("~/Carrito.aspx") %>">Volver al carrito</a>
            </div>

            <div class="row g-4">
                <div class="col-lg-7">
                    <div class="form-panel">
                        <asp:ValidationSummary ID="vsCheckout" runat="server" ValidationGroup="Checkout"
                            CssClass="alert alert-danger" HeaderText="Revisa estos campos:" />
                        <asp:Label ID="lblMensaje" runat="server" Visible="false" />

                        <div class="mb-3">
                            <asp:Label ID="lblNombre" runat="server" AssociatedControlID="txtNombre"
                                CssClass="form-label">Nombre completo</asp:Label>
                            <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control form-control-lg"
                                MaxLength="80" autocomplete="name" required="required" />
                            <asp:RequiredFieldValidator ID="rfvNombre" runat="server" ControlToValidate="txtNombre"
                                ValidationGroup="Checkout" Display="Dynamic" CssClass="text-danger small mt-1"
                                ErrorMessage="El nombre completo es obligatorio." Text="El nombre completo es obligatorio." />
                            <asp:RegularExpressionValidator ID="revNombre" runat="server" ControlToValidate="txtNombre"
                                ValidationGroup="Checkout" Display="Dynamic" CssClass="text-danger small mt-1"
                                ValidationExpression="^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ .'-]{3,80}$"
                                ErrorMessage="El nombre debe tener de 3 a 80 caracteres y solo letras."
                                Text="El nombre debe tener de 3 a 80 caracteres y solo letras." />
                        </div>

                        <div class="mb-3">
                            <asp:Label ID="lblCorreo" runat="server" AssociatedControlID="txtCorreo"
                                CssClass="form-label">Correo electronico</asp:Label>
                            <asp:TextBox ID="txtCorreo" runat="server" TextMode="Email" CssClass="form-control form-control-lg"
                                MaxLength="120" autocomplete="email" required="required" />
                            <asp:RequiredFieldValidator ID="rfvCorreo" runat="server" ControlToValidate="txtCorreo"
                                ValidationGroup="Checkout" Display="Dynamic" CssClass="text-danger small mt-1"
                                ErrorMessage="El correo es obligatorio." Text="El correo es obligatorio." />
                            <asp:RegularExpressionValidator ID="revCorreo" runat="server" ControlToValidate="txtCorreo"
                                ValidationGroup="Checkout" Display="Dynamic" CssClass="text-danger small mt-1"
                                ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$"
                                ErrorMessage="Ingresa un correo valido." Text="Ingresa un correo valido." />
                        </div>

                        <div class="mb-3">
                            <asp:Label ID="lblTelefono" runat="server" AssociatedControlID="txtTelefono"
                                CssClass="form-label">Telefono</asp:Label>
                            <asp:TextBox ID="txtTelefono" runat="server" CssClass="form-control form-control-lg"
                                MaxLength="20" autocomplete="tel" inputmode="tel" required="required" />
                            <asp:RequiredFieldValidator ID="rfvTelefono" runat="server" ControlToValidate="txtTelefono"
                                ValidationGroup="Checkout" Display="Dynamic" CssClass="text-danger small mt-1"
                                ErrorMessage="El telefono es obligatorio." Text="El telefono es obligatorio." />
                            <asp:RegularExpressionValidator ID="revTelefono" runat="server" ControlToValidate="txtTelefono"
                                ValidationGroup="Checkout" Display="Dynamic" CssClass="text-danger small mt-1"
                                ValidationExpression="^[0-9+\-\s()]{7,20}$"
                                ErrorMessage="El telefono debe tener de 7 a 20 caracteres validos."
                                Text="El telefono debe tener de 7 a 20 caracteres validos." />
                        </div>

                        <div class="mb-3">
                            <asp:Label ID="lblDireccion" runat="server" AssociatedControlID="txtDireccion"
                                CssClass="form-label">Direccion</asp:Label>
                            <asp:TextBox ID="txtDireccion" runat="server" TextMode="MultiLine" Rows="3"
                                CssClass="form-control form-control-lg" MaxLength="220"
                                autocomplete="street-address" required="required" />
                            <asp:RequiredFieldValidator ID="rfvDireccion" runat="server" ControlToValidate="txtDireccion"
                                ValidationGroup="Checkout" Display="Dynamic" CssClass="text-danger small mt-1"
                                ErrorMessage="La direccion es obligatoria." Text="La direccion es obligatoria." />
                            <asp:RegularExpressionValidator ID="revDireccion" runat="server" ControlToValidate="txtDireccion"
                                ValidationGroup="Checkout" Display="Dynamic" CssClass="text-danger small mt-1"
                                ValidationExpression="^[\s\S]{10,220}$"
                                ErrorMessage="La direccion debe tener entre 10 y 220 caracteres."
                                Text="La direccion debe tener entre 10 y 220 caracteres." />
                        </div>

                        <div class="mb-4">
                            <asp:Label ID="lblCiudad" runat="server" AssociatedControlID="txtCiudad"
                                CssClass="form-label">Ciudad</asp:Label>
                            <asp:TextBox ID="txtCiudad" runat="server" CssClass="form-control form-control-lg"
                                MaxLength="60" autocomplete="address-level2" required="required" />
                            <asp:RequiredFieldValidator ID="rfvCiudad" runat="server" ControlToValidate="txtCiudad"
                                ValidationGroup="Checkout" Display="Dynamic" CssClass="text-danger small mt-1"
                                ErrorMessage="La ciudad es obligatoria." Text="La ciudad es obligatoria." />
                            <asp:RegularExpressionValidator ID="revCiudad" runat="server" ControlToValidate="txtCiudad"
                                ValidationGroup="Checkout" Display="Dynamic" CssClass="text-danger small mt-1"
                                ValidationExpression="^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ .'-]{2,60}$"
                                ErrorMessage="La ciudad debe tener de 2 a 60 caracteres y solo letras."
                                Text="La ciudad debe tener de 2 a 60 caracteres y solo letras." />
                        </div>

                        <asp:Button ID="btnConfirmar" runat="server" Text="Confirmar pedido"
                            ValidationGroup="Checkout" CssClass="btn btn-primary btn-lg w-100"
                            OnClick="btnConfirmar_Click" />
                    </div>
                </div>

                <div class="col-lg-5">
                    <aside class="summary-box checkout-summary">
                        <h2>Resumen de compra</h2>
                        <asp:Repeater ID="rptResumen" runat="server">
                            <ItemTemplate>
                                <div class="checkout-line">
                                    <span><%#: Eval("ProductName") %> x <%#: Eval("Quantity") %></span>
                                    <strong><%# Eval("LineTotal", "{0:C}") %></strong>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                        <div class="summary-row">
                            <span>Subtotal</span>
                            <asp:Label ID="lblSubtotal" runat="server" />
                        </div>
                        <div class="summary-row">
                            <span>IVA 13%</span>
                            <asp:Label ID="lblImpuestos" runat="server" />
                        </div>
                        <div class="summary-total">
                            <span>Total</span>
                            <asp:Label ID="lblTotal" runat="server" />
                        </div>
                    </aside>
                </div>
            </div>
        </asp:Panel>
    </section>
</asp:Content>
