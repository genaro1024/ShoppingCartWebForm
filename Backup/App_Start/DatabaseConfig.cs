using ShoppingCartWebForm.Data;

namespace ShoppingCartWebForm.App_Start
{
    public static class DatabaseConfig
    {
        public static void Inicializar()
        {
            // Dejamos la carga inicial en un solo punto para que la aplicacion arranque siempre con datos utiles.
            ShoppingCartContext.Initialize();
        }
    }
}
