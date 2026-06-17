using System;
using System.Web.UI;
using ShoppingCartWebForm.Business;
using ShoppingCartWebForm.Data;

namespace ShoppingCartWebForm
{
    public partial class PedidoConfirmado : Page
    {
        private readonly OrderService orderService = new OrderService(new OrderRepository());

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarPedido();
            }
        }

        private void CargarPedido()
        {
            int orderId;

            if (!int.TryParse(Request.QueryString["id"], out orderId))
            {
                MostrarNoEncontrado();
                return;
            }

            var order = orderService.ObtenerPedido(orderId);

            if (order == null)
            {
                MostrarNoEncontrado();
                return;
            }

            pnlNoEncontrado.Visible = false;
            pnlPedido.Visible = true;

            lblNumero.Text = "#" + order.OrderId;
            lblFecha.Text = order.CreatedAt.ToString("dd/MM/yyyy HH:mm");
            lblCliente.Text = order.CustomerName + " - " + order.CustomerEmail;
            lblEntrega.Text = order.ShippingAddress + ", " + order.ShippingCity;

            rptItems.DataSource = order.Items;
            rptItems.DataBind();

            lblSubtotal.Text = order.Subtotal.ToString("C");
            lblImpuestos.Text = order.Taxes.ToString("C");
            lblTotal.Text = order.Total.ToString("C");
        }

        private void MostrarNoEncontrado()
        {
            pnlNoEncontrado.Visible = true;
            pnlPedido.Visible = false;
        }
    }
}
