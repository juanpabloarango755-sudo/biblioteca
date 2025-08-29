using bibliotecaa.Models;
using Microsoft.EntityFrameworkCore;

namespace bibliotecaa.Data
{
    /// <summary>
    /// Clase estática que contiene métodos para inicializar datos de ejemplo en la base de datos
    /// Se ejecuta automáticamente cuando la aplicación arranca por primera vez
    /// </summary>
    public static class SeedData
    {
        /// <summary>
        /// Método principal que inicializa datos de ejemplo en la base de datos
        /// Solo se ejecuta si la base de datos está vacía para evitar duplicados
        /// </summary>
        /// <param name="serviceProvider">Proveedor de servicios para obtener el contexto de base de datos</param>
        public static void Initialize(IServiceProvider serviceProvider)
        {
            // Crear un contexto de base de datos usando el proveedor de servicios
            using (var context = new BibliotecaContext(
                serviceProvider.GetRequiredService<DbContextOptions<BibliotecaContext>>()))
            {
                // Verificar si ya existen datos en alguna de las tablas
                // Si hay datos, no se ejecuta la inicialización para evitar duplicados
                if (context.Libros.Any() || context.Usuarios.Any() || context.Prestamos.Any())
                {
                    return; // La base de datos ya tiene datos, no inicializar
                }

                // ============================================================================
                // CREAR LIBROS DE EJEMPLO
                // ============================================================================
                Console.WriteLine("Creando libros de ejemplo...");
                
                // Array de libros clásicos y populares para el catálogo de ejemplo
                var libros = new Libro[]
                {
                    new Libro { 
                        Titulo = "El Señor de los Anillos", 
                        Autor = "J.R.R. Tolkien", 
                        Genero = "Ficción", 
                        AnioPublicacion = 1954 
                    },
                    new Libro { 
                        Titulo = "Cien años de soledad", 
                        Autor = "Gabriel García Márquez", 
                        Genero = "Ficción", 
                        AnioPublicacion = 1967 
                    },
                    new Libro { 
                        Titulo = "1984", 
                        Autor = "George Orwell", 
                        Genero = "Ciencia Ficción", 
                        AnioPublicacion = 1949 
                    },
                    new Libro { 
                        Titulo = "Don Quijote de la Mancha", 
                        Autor = "Miguel de Cervantes", 
                        Genero = "Ficción", 
                        AnioPublicacion = 1605 
                    },
                    new Libro { 
                        Titulo = "El Principito", 
                        Autor = "Antoine de Saint-Exupéry", 
                        Genero = "Ficción", 
                        AnioPublicacion = 1943 
                    }
                };

                // Agregar todos los libros al contexto y guardar en la base de datos
                context.Libros.AddRange(libros);
                context.SaveChanges();
                Console.WriteLine($"Se crearon {libros.Length} libros de ejemplo");

                // ============================================================================
                // CREAR USUARIOS DE EJEMPLO
                // ============================================================================
                Console.WriteLine("Creando usuarios de ejemplo...");
                
                // Array de usuarios ficticios para probar el sistema
                var usuarios = new Usuario[]
                {
                    new Usuario { 
                        Nombre = "María González", 
                        Direccion = "Calle Principal 123, Ciudad", 
                        NumeroTelefono = "300-123-4567" 
                    },
                    new Usuario { 
                        Nombre = "Carlos Rodríguez", 
                        Direccion = "Avenida Central 456, Ciudad", 
                        NumeroTelefono = "300-234-5678" 
                    },
                    new Usuario { 
                        Nombre = "Ana Martínez", 
                        Direccion = "Carrera 7 #45-67, Ciudad", 
                        NumeroTelefono = "300-345-6789" 
                    },
                    new Usuario { 
                        Nombre = "Luis Pérez", 
                        Direccion = "Calle 15 #23-45, Ciudad", 
                        NumeroTelefono = "300-456-7890" 
                    },
                    new Usuario { 
                        Nombre = "Sofia López", 
                        Direccion = "Avenida 68 #12-34, Ciudad", 
                        NumeroTelefono = "300-567-8901" 
                    }
                };

                // Agregar todos los usuarios al contexto y guardar en la base de datos
                context.Usuarios.AddRange(usuarios);
                context.SaveChanges();
                Console.WriteLine($"Se crearon {usuarios.Length} usuarios de ejemplo");

                // ============================================================================
                // CREAR PRÉSTAMOS DE EJEMPLO
                // ============================================================================
                Console.WriteLine("Creando préstamos de ejemplo...");
                
                // Array de préstamos con diferentes estados (activos, devueltos, vencidos)
                var prestamos = new Prestamo[]
                {
                    // Préstamo devuelto (fecha de fin establecida)
                    new Prestamo { 
                        LibroId = libros[0].Id, // El Señor de los Anillos
                        UsuarioId = usuarios[0].Id, // María González
                        FechaInicio = DateTime.Now.AddDays(-10), // Prestado hace 10 días
                        FechaFin = DateTime.Now.AddDays(-2) // Devuelto hace 2 días
                    },
                    
                    // Préstamo activo (sin fecha de fin)
                    new Prestamo { 
                        LibroId = libros[1].Id, // Cien años de soledad
                        UsuarioId = usuarios[1].Id, // Carlos Rodríguez
                        FechaInicio = DateTime.Now.AddDays(-5), // Prestado hace 5 días
                        FechaFin = null // Aún no ha sido devuelto
                    },
                    
                    // Préstamo devuelto
                    new Prestamo { 
                        LibroId = libros[2].Id, // 1984
                        UsuarioId = usuarios[2].Id, // Ana Martínez
                        FechaInicio = DateTime.Now.AddDays(-15), // Prestado hace 15 días
                        FechaFin = DateTime.Now.AddDays(-8) // Devuelto hace 8 días
                    },
                    
                    // Préstamo activo (reciente)
                    new Prestamo { 
                        LibroId = libros[3].Id, // Don Quijote
                        UsuarioId = usuarios[3].Id, // Luis Pérez
                        FechaInicio = DateTime.Now.AddDays(-3), // Prestado hace 3 días
                        FechaFin = null // Aún no ha sido devuelto
                    },
                    
                    // Préstamo devuelto (antiguo)
                    new Prestamo { 
                        LibroId = libros[4].Id, // El Principito
                        UsuarioId = usuarios[4].Id, // Sofia López
                        FechaInicio = DateTime.Now.AddDays(-20), // Prestado hace 20 días
                        FechaFin = DateTime.Now.AddDays(-12) // Devuelto hace 12 días
                    }
                };

                // Agregar todos los préstamos al contexto y guardar en la base de datos
                context.Prestamos.AddRange(prestamos);
                context.SaveChanges();
                Console.WriteLine($"Se crearon {prestamos.Length} préstamos de ejemplo");

                // ============================================================================
                // RESUMEN DE LA INICIALIZACIÓN
                // ============================================================================
                Console.WriteLine("==========================================");
                Console.WriteLine("INICIALIZACIÓN DE DATOS COMPLETADA");
                Console.WriteLine("==========================================");
                Console.WriteLine($"- Libros creados: {libros.Length}");
                Console.WriteLine($"- Usuarios creados: {usuarios.Length}");
                Console.WriteLine($"- Préstamos creados: {prestamos.Length}");
                Console.WriteLine("==========================================");
            }
        }
    }
} 