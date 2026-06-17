using System;
using System.Web;
using ShoppingCartWebForm.App_Start;

namespace ShoppingCartWebForm
{
    public class Global : HttpApplication
    {
        protected void Application_Start(object sender, EventArgs e)
        {
            DatabaseConfig.Inicializar();
        }
    }
}
