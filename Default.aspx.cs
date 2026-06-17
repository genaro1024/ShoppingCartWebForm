using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using ShoppingCartWebForm.Business;
using ShoppingCartWebForm.Data;

namespace ShoppingCartWebForm
{
    public partial class _Default : Page
    {
        private readonly ProductService productService = new ProductService(new ProductRepository());
        private readonly CartService cartService = new CartService(new ProductRepository());

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarProductos();
            }
        }

        protected void rptProductos_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (!string.Equals(e.CommandName, "Agregar", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            Page.Validate("Productos");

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

            try
            {
                var productId = Convert.ToInt32(e.CommandArgument);
                cartService.AgregarProducto(productId, quantity);
                MostrarMensaje("Producto agregado al carrito.", true);
                CargarProductos();
            }
            catch (Exception ex)
            {
                MostrarMensaje(ex.Message, false);
            }
        }

        private void CargarProductos()
        {
            rptProductos.DataSource = productService.ObtenerProductosDisponibles();
            rptProductos.DataBind();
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
