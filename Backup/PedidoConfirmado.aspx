<%@ Page Title="Pedido confirmado" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="PedidoConfirmado.aspx.cs" Inherits="ShoppingCartWebForm.PedidoConfirmado" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <section class="container page-section">
        <asp:Panel ID="pnlNoEncontrado" runat="server" CssClass="empty-state" Visible="false">
            <h1>No encontramos ese pedido</h1>
            <p>No pudimos mostrar el detalle en este momento. Puedes volver al catalogo e iniciar una nueva compra.</p>
            <a class="btn btn-primary btn-lg" href="<%= ResolveUrl("~/Default.aspx") %>">Volver al catalogo</a>
        </asp:Panel>

        <asp:Panel ID="pnlPedido" runat="server" Visible="false">
            <div class="confirmation-banner">
                <p class="section-label">Pedido confirmado</p>
                <h1>Gracias por tu compra</h1>
                <p>Recibimos tu pedido y preparamos el resumen para que puedas revisarlo.</p>
            </div>

            <div class="row g-4">
                <div class="col-lg-7">
                    <div class="order-panel">
                        <h2>Detalle del pedido</h2>
                        <dl class="order-details">
                            <dt>Numero</dt>
                            <dd><asp:Label ID="lblNumero" runat="server" /></dd>
                            <dt>Fecha</dt>
                            <dd><asp:Label ID="lblFecha" runat="server" /></dd>
                            <dt>Cliente</dt>
                            <dd><asp:Label ID="lblCliente" runat="server" /></dd>
                            <dt>Entrega</dt>
                            <dd><asp:Label ID="lblEntrega" runat="server" /></dd>
                        </dl>
                    </div>
                </div>
                <div class="col-lg-5">
                    <aside class="summary-box">
                        <h2>Productos</h2>
                        <asp:Repeater ID="rptItems" runat="server">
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
                        <a class="btn btn-outline-dark w-100 mt-3" href="<%= ResolveUrl("~/Default.aspx") %>">Nueva compra</a>
                    </aside>
                </div>
            </div>
        </asp:Panel>
    </section>
</asp:Content>
