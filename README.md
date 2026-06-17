# ComprameYa!

Carrito de compra hecho con ASP.NET Web Forms, Bootstrap y Entity Framework Core en memoria.

## Estructura

- `Models`: entidades y validaciones con DataAnnotations.
- `Data`: `DbContext` Code First en memoria y repositorios.
- `Business`: reglas del carrito, productos, checkout y pedidos.
- `*.aspx`: paginas Web Forms usando `Site.Master`.
- `Content/site.css`: estilos visuales sobre Bootstrap.

## Ejecutar

1. Abre `ComprameYa.sln` en Visual Studio 2026 o superior.
2. Asegurate de tener instalada la carga de trabajo **ASP.NET and web development** y el targeting pack de **.NET Framework 4.8**.
3. Restaura los paquetes NuGet.
4. Ejecuta con IIS Express.

La base de datos se inicializa en memoria al arrancar la aplicacion, con productos de ejemplo.
