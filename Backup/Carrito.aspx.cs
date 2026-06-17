using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using ShoppingCartWebForm.Business;
using ShoppingCartWebForm.Data;

namespace ShoppingCartWebForm
{
    public partial class Carrito : Page
    {
        private readonly CartService cartService = new CartService(new ProductRepository());

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ActualizarVista();
            }
        }

        protected void rptCarrito_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            var productId = Convert.ToInt32(e.CommandArgument);

            try
            {
                if (string.Equals(e.CommandName, "Eliminar", StringComparison.OrdinalIgnoreCase))
                {
                    cartService.EliminarProducto(productId);
                    MostrarMensaje("Producto eliminado del carrito.", true);
                    ActualizarVista();
                    return;
                }

                if (string.Equals(e.CommandName, "Actualizar", StringComparison.OrdinalIgnoreCase))
                {
                    Page.Validate("Carrito");

                    if (!Page.IsValid)
                    {
                        return;
                    }

                    var quantityTextBox = (TextBox)e.Item.FindControl("txtCantidad");
                    int quantity;

                    if (!int.TryParse(quantityTextBox.Text, out quantity))
                    {
                        MostrarMensaje("Ingresa una cantidad numerica.", false);
                        return;
                    }

                    cartService.ActualizarCantidad(productId, quantity);
                    MostrarMensaje("Carrito actualizado.", true);
                    ActualizarVista();
                }
            }
            catch (Exception ex)
            {
                MostrarMensaje(ex.Message, false);
            }
        }

        protected void btnVaciar_Click(object sender, EventArgs e)
        {
            cartService.Vaciar();
            MostrarMensaje("Carrito vaciado.", true);
            ActualizarVista();
        }

        private void ActualizarVista()
        {
            var summary = cartService.ObtenerResumen();
            var hasItems = summary.Items.Count > 0;

            pnlVacio.Visible = !hasItems;
            pnlCarrito.Visible = hasItems;

            if (!hasItems)
            {
                return;
            }

            rptCarrito.DataSource = summary.Items;
            rptCarrito.DataBind();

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
    }
}
