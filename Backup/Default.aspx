<%@ Page Title="Productos" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="ShoppingCartWebForm._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <section class="hero-section">
        <div class="container">
            <div class="row align-items-center g-4">
                <div class="col-lg-7">
                    <p class="section-label">Compra simple y rapida</p>
                    <h1>Productos listos para agregar al carrito.</h1>
                    <p class="hero-copy">
                        Encuentra articulos practicos para tu dia a dia y arma tu compra en pocos pasos.
                    </p>
                    <div class="d-flex flex-wrap gap-2">
                        <a class="btn btn-light btn-lg" href="#catalogo">Ver catalogo</a>
                        <a class="btn btn-outline-light btn-lg" href="<%= ResolveUrl("~/Carrito.aspx") %>">Ir al carrito</a>
                    </div>
                </div>
                <div class="col-lg-5">
                    <div class="hero-board" aria-label="Resumen visual del catalogo">
                        <div>
                            <strong>6</strong>
                            <span>productos iniciales</span>
                        </div>
                        <div>
                            <strong>13%</strong>
                            <span>IVA calculado</span>
                        </div>
                        <div>
                            <strong>24h</strong>
                            <span>atencion disponible</span>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </section>

    <section id="catalogo" class="container catalog-section">
        <div class="section-heading">
            <div>
                <p class="section-label text-teal">Catalogo</p>
                <h2>Elige tus productos</h2>
            </div>
            <p>Elige la cantidad que necesitas y revisa tu total antes de confirmar la compra.</p>
        </div>

        <asp:ValidationSummary ID="vsProductos" runat="server" ValidationGroup="Productos"
            CssClass="alert alert-danger" HeaderText="Revisa estos campos:" />
        <asp:Label ID="lblMensaje" runat="server" Visible="false" />

        <asp:Repeater ID="rptProductos" runat="server" OnItemCommand="rptProductos_ItemCommand">
            <HeaderTemplate>
                <div class="row row-cols-1 row-cols-md-2 row-cols-xl-3 g-4">
            </HeaderTemplate>
            <ItemTemplate>
                <div class="col">
                    <article class="product-card h-100">
                        <asp:Image ID="imgProducto" runat="server" ImageUrl='<%# Eval("ImageUrl") %>'
                            AlternateText='<%# "Imagen de " + Eval("Name") %>' CssClass="product-image" />
                        <div class="product-body">
                            <span class="product-category"><%#: Eval("Category") %></span>
                            <h3><%#: Eval("Name") %></h3>
                            <p><%#: Eval("Description") %></p>
                            <div class="product-meta">
                                <strong><%# Eval("Price", "{0:C}") %></strong>
                                <span>Stock: <%#: Eval("Stock") %></span>
                            </div>
                            <asp:HiddenField ID="hfProductId" runat="server" Value='<%# Eval("ProductId") %>' />
                            <div class="mt-3">
                                <asp:Label ID="lblCantidad" runat="server" AssociatedControlID="txtCantidad"
                                    CssClass="form-label">Cantidad</asp:Label>
                                <asp:TextBox ID="txtCantidad" runat="server" Text="1" TextMode="Number" MaxLength="3"
                                    CssClass="form-control" min="1" max='<%# Eval("Stock") %>' inputmode="numeric" required="required" />
                                <asp:RequiredFieldValidator ID="rfvCantidad" runat="server" ControlToValidate="txtCantidad"
                                    ValidationGroup="Productos" Display="Dynamic" CssClass="text-danger small mt-1"
                                    ErrorMessage="La cantidad es obligatoria." Text="La cantidad es obligatoria." />
                                <asp:RangeValidator ID="rvCantidad" runat="server" ControlToValidate="txtCantidad"
                                    ValidationGroup="Productos" Display="Dynamic" Type="Integer" MinimumValue="1"
                                    MaximumValue='<%# Eval("Stock") %>' CssClass="text-danger small mt-1"
                                    ErrorMessage="La cantidad debe estar dentro del stock disponible."
                                    Text="La cantidad debe estar dentro del stock disponible." />
                            </div>
                            <asp:Button ID="btnAgregar" runat="server" Text="Agregar al carrito"
                                CommandName="Agregar" CommandArgument='<%# Eval("ProductId") %>'
                                ValidationGroup="Productos" CssClass="btn btn-primary w-100 mt-3" />
                        </div>
                    </article>
                </div>
            </ItemTemplate>
            <FooterTemplate>
                </div>
            </FooterTemplate>
        </asp:Repeater>
    </section>
</asp:Content>
