using bibliotecaa.Data;
using Microsoft.EntityFrameworkCore;

// ============================================================================
// CONFIGURACIÓN PRINCIPAL DE LA APLICACIÓN ASP.NET CORE
// ============================================================================
// Este archivo es el punto de entrada de la aplicación y configura todos los servicios

// Crear el constructor de la aplicación web
var builder = WebApplication.CreateBuilder(args);

// ============================================================================
// REGISTRO DE SERVICIOS EN EL CONTENEDOR DE DEPENDENCIAS
// ============================================================================

// Agregar servicios para controladores MVC (Model-View-Controller)
// Esto permite usar controladores para manejar las peticiones HTTP
builder.Services.AddControllersWithViews();

// Agregar servicios para Razor Pages
// Razor Pages es una alternativa a MVC que combina la lógica y la vista en un solo archivo
builder.Services.AddRazorPages();

// Configurar Entity Framework Core con SQL Server
// Esto registra el contexto de base de datos para que esté disponible en toda la aplicación
builder.Services.AddDbContext<BibliotecaContext>(options =>
    // Usar SQL Server como proveedor de base de datos
    options.UseSqlServer(
        // Obtener la cadena de conexión desde el archivo de configuración
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// ============================================================================
// CONSTRUCCIÓN DE LA APLICACIÓN
// ============================================================================
var app = builder.Build();

// ============================================================================
// CONFIGURACIÓN DEL PIPELINE DE PETICIONES HTTP
// ============================================================================

// Configurar el entorno de ejecución
if (!app.Environment.IsDevelopment())
{
    // En producción, redirigir errores a una página personalizada
    app.UseExceptionHandler("/Home/Error");
    
    // Configurar HSTS (HTTP Strict Transport Security)
    // HSTS fuerza a los navegadores a usar HTTPS en lugar de HTTP
    app.UseHsts();
}

// Redirigir automáticamente de HTTP a HTTPS
// Esto mejora la seguridad de la aplicación
app.UseHttpsRedirection();

// Servir archivos estáticos (CSS, JavaScript, imágenes)
// Los archivos en la carpeta wwwroot se sirven directamente
app.UseStaticFiles();

// Configurar el enrutamiento de la aplicación
// Esto determina cómo se mapean las URLs a controladores y acciones
app.UseRouting();

// Configurar la autenticación y autorización
// Por ahora solo se configura la autorización básica
app.UseAuthorization();

// ============================================================================
// CONFIGURACIÓN DE RUTAS
// ============================================================================

// Configurar la ruta por defecto para controladores MVC
// Patrón: {controller=Home}/{action=Index}/{id?}
// - controller: nombre del controlador (por defecto "Home")
// - action: nombre de la acción (por defecto "Index")
// - id: parámetro opcional
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Configurar rutas para Razor Pages
// Las páginas Razor se mapean automáticamente basándose en su ubicación en la carpeta Pages
app.MapRazorPages();

// ============================================================================
// INICIALIZACIÓN DE DATOS DE EJEMPLO
// ============================================================================
// Crear un scope para acceder a los servicios registrados
// using (var scope = app.Services.CreateScope())
// {
//     // Obtener el proveedor de servicios
//     var services = scope.ServiceProvider;
//     try
//     {
//         // Inicializar datos de ejemplo en la base de datos
//         // Esto crea libros, usuarios y préstamos de prueba si la base de datos está vacía
//         SeedData.Initialize(services);
//     }
//     catch (Exception ex)
//     {
//         // Si ocurre un error durante la inicialización, registrarlo en el log
//         var logger = services.GetRequiredService<ILogger<Program>>();
//         logger.LogError(ex, "Ocurrió un error al inicializar la base de datos.");
//     }
// }

// ============================================================================
// INICIAR LA APLICACIÓN
// ============================================================================
// La aplicación comienza a escuchar peticiones HTTP en el puerto configurado
app.Run();
