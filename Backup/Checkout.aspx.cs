using System;
using System.ComponentModel.DataAnnotations;
using System.Web.UI;
using ShoppingCartWebForm.Business;
using ShoppingCartWebForm.Data;
using ShoppingCartWebForm.Models;

namespace ShoppingCartWebForm
{
    public partial class Checkout : Page
    {
        private readonly CartService cartService = new CartService(new ProductRepository());
        private readonly CheckoutService checkoutService = new CheckoutService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                MostrarResumen();
            }
        }

        protected void btnConfirmar_Click(object sender, EventArgs e)
        {
            Page.Validate("Checkout");

            if (!Page.IsValid)
            {
                return;
            }

            try
            {
                var order = checkoutService.CrearPedido(new CustomerInfo
                {
                    FullName = Limpiar(txtNombre.Text),
                    Email = Limpiar(txtCorreo.Text),
                    Phone = Limpiar(txtTelefono.Text),
                    Address = Limpiar(txtDireccion.Text),
                    City = Limpiar(txtCiudad.Text)
                });

                Response.Redirect(ResolveUrl("~/PedidoConfirmado.aspx?id=" + order.OrderId), false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (ValidationException ex)
            {
                MostrarMensaje(ex.Message, false);
            }
            catch (Exception ex)
            {
                MostrarMensaje(ex.Message, false);
            }
        }

        private void MostrarResumen()
        {
            var summary = cartService.ObtenerResumen();
            var hasItems = summary.Items.Count > 0;

            pnlCarritoVacio.Visible = !hasItems;
            pnlCheckout.Visible = hasItems;

            if (!hasItems)
            {
                return;
            }

            rptResumen.DataSource = summary.Items;
            rptResumen.DataBind();

            lblSubtotal.Text = summary.Subtotal.ToString("C");
            lblImpuestos.Text = summary.Taxes.ToString("C");
            lblTotal.Text = summary.Total.ToString("C");
        }

        private void MostrarMensaje(string message, bool success)
        {
            lblMensaje.Text = message;
            lblMensaje.Visible = true;
            lblMensaje.CssClass = success
                ? "alert alert-success d-block"
                : "alert alert-danger d-block";
        }

        private static string Limpiar(string value)
        {
            return (value ?? string.Empty).Trim();
        }
    }
}
