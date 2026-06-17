<%@ Page Title="Carrito" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Carrito.aspx.cs" Inherits="ShoppingCartWebForm.Carrito" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <section class="container page-section">
        <div class="section-heading">
            <div>
                <p class="section-label text-teal">Tu carrito</p>
                <h1>Revisa tu compra</h1>
            </div>
            <a class="btn btn-outline-dark" href="<%= ResolveUrl("~/Default.aspx") %>">Seguir comprando</a>
        </div>

        <asp:Panel ID="pnlVacio" runat="server" CssClass="empty-state">
            <h2>Tu carrito esta vacio</h2>
            <p>Agrega productos desde el catalogo para ver el resumen aqui.</p>
            <a class="btn btn-primary btn-lg" href="<%= ResolveUrl("~/Default.aspx") %>">Ver productos</a>
        </asp:Panel>

        <asp:Panel ID="pnlCarrito" runat="server" Visible="false">
            <asp:ValidationSummary ID="vsCarrito" runat="server" ValidationGroup="Carrito"
                CssClass="alert alert-danger" HeaderText="Revisa estas cantidades:" />
            <asp:Label ID="lblMensaje" runat="server" Visible="false" />

            <div class="row g-4">
                <div class="col-lg-8">
                    <asp:Repeater ID="rptCarrito" runat="server" OnItemCommand="rptCarrito_ItemCommand">
                        <HeaderTemplate>
                            <div class="table-responsive cart-table-wrap">
                                <table class="table align-middle cart-table">
                                    <thead>
                                        <tr>
                                            <th scope="col">Producto</th>
                                            <th scope="col">Precio</th>
                                            <th scope="col">Cantidad</th>
                                            <th scope="col">Total</th>
                                            <th scope="col" class="text-end">Accion</th>
                                        </tr>
                                    </thead>
                                    <tbody>
                        </HeaderTemplate>
                        <ItemTemplate>
                                        <tr>
                                            <td>
                                                <div class="cart-product">
                                                    <asp:Image ID="imgProducto" runat="server" ImageUrl='<%# Eval("ImageUrl") %>'
                                                        AlternateText='<%# "Imagen de " + Eval("ProductName") %>' />
                                                    <div>
                                                        <strong><%#: Eval("ProductName") %></strong>
                                                        <span>Stock disponible: <%#: Eval("Stock") %></span>
                                                    </div>
                                                </div>
                                            </td>
                                            <td><%# Eval("UnitPrice", "{0:C}") %></td>
                                            <td class="quantity-cell">
                                                <asp:TextBox ID="txtCantidad" runat="server" Text='<%# Eval("Quantity") %>'
                                                    TextMode="Number" MaxLength="3" CssClass="form-control" min="1"
                                                    max='<%# Eval("Stock") %>' inputmode="numeric" required="required" />
                                                <asp:RequiredFieldValidator ID="rfvCantidad" runat="server" ControlToValidate="txtCantidad"
                                                    ValidationGroup="Carrito" Display="Dynamic" CssClass="text-danger small mt-1"
                                                    ErrorMessage="La cantidad es obligatoria." Text="Requerida." />
                                                <asp:RangeValidator ID="rvCantidad" runat="server" ControlToValidate="txtCantidad"
                                                    ValidationGroup="Carrito" Display="Dynamic" Type="Integer" MinimumValue="1"
                                                    MaximumValue='<%# Eval("Stock") %>' CssClass="text-danger small mt-1"
                                                    ErrorMessage="Una cantidad supera el stock disponible." Text="Fuera de stock." />
                                            </td>
                                            <td><strong><%# Eval("LineTotal", "{0:C}") %></strong></td>
                                            <td class="text-end">
                                                <div class="d-flex justify-content-end gap-2">
                                                    <asp:Button ID="btnActualizar" runat="server" Text="Actualizar"
                                                        CommandName="Actualizar" CommandArgument='<%# Eval("ProductId") %>'
                                                        ValidationGroup="Carrito" CssClass="btn btn-sm btn-outline-primary" />
                                                    <asp:LinkButton ID="btnEliminar" runat="server" Text="Quitar"
                                                        CommandName="Eliminar" CommandArgument='<%# Eval("ProductId") %>'
                                                        CausesValidation="false" CssClass="btn btn-sm btn-outline-danger" />
                                                </div>
                                            </td>
                                        </tr>
                        </ItemTemplate>
                        <FooterTemplate>
                                    </tbody>
                                </table>
                            </div>
                        </FooterTemplate>
                    </asp:Repeater>
                </div>
                <div class="col-lg-4">
                    <aside class="summary-box">
                        <h2>Resumen</h2>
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
                        <a class="btn btn-primary btn-lg w-100" href="<%= ResolveUrl("~/Checkout.aspx") %>">Finalizar compra</a>
                        <asp:Button ID="btnVaciar" runat="server" Text="Vaciar carrito"
                            CausesValidation="false" CssClass="btn btn-link text-danger w-100 mt-2"
                            OnClick="btnVaciar_Click" />
                    </aside>
                </div>
            </div>
        </asp:Panel>
    </section>
</asp:Content>
