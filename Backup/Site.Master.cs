using System;
using System.Web.UI;
using ShoppingCartWebForm.Business;
using ShoppingCartWebForm.Data;

namespace ShoppingCartWebForm
{
    public partial class SiteMaster : MasterPage
    {
        protected void Page_PreRender(object sender, EventArgs e)
        {
            var cartService = new CartService(new ProductRepository());
            litCartCount.Text = cartService.ObtenerResumen().TotalItems.ToString();
        }
    }
}
