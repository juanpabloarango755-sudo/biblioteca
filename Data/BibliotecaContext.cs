using Microsoft.EntityFrameworkCore;
using bibliotecaa.Models;

namespace bibliotecaa.Data
{
    /// <summary>
    /// Contexto de Entity Framework para la base de datos de la biblioteca
    /// Esta clase maneja la conexión con la base de datos y define las tablas
    /// </summary>
    public class BibliotecaContext : DbContext
    {
        /// <summary>
        /// Constructor del contexto que recibe las opciones de configuración
        /// Las opciones incluyen la cadena de conexión y configuraciones de Entity Framework
        /// </summary>
        /// <param name="options">Opciones de configuración del contexto</param>
        public BibliotecaContext(DbContextOptions<BibliotecaContext> options) : base(options) { }

        /// <summary>
        /// DbSet que representa la tabla de Libros en la base de datos
        /// Permite realizar operaciones CRUD (Crear, Leer, Actualizar, Eliminar) en la tabla Libros
        /// </summary>
        public DbSet<Libro> Libros { get; set; }

        /// <summary>
        /// DbSet que representa la tabla de Usuarios en la base de datos
        /// Permite realizar operaciones CRUD en la tabla Usuarios
        /// </summary>
        public DbSet<Usuario> Usuarios { get; set; }

        /// <summary>
        /// DbSet que representa la tabla de Préstamos en la base de datos
        /// Permite realizar operaciones CRUD en la tabla Préstamos
        /// Esta tabla tiene relaciones con Libros y Usuarios
        /// </summary>
        public DbSet<Prestamo> Prestamos { get; set; }

        /// <summary>
        /// Método que se ejecuta cuando se crea el modelo de la base de datos
        /// Aquí se pueden configurar relaciones, índices y restricciones adicionales
        /// </summary>
        /// <param name="modelBuilder">Constructor del modelo de Entity Framework</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración de la tabla Libros
            modelBuilder.Entity<Libro>(entity =>
            {
                // Configurar el nombre de la tabla
                entity.ToTable("Libros");
                
                // Configurar la clave primaria
                entity.HasKey(e => e.Id);
                
                // Configurar que el Id se genere automáticamente
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                
                // Configurar restricciones en el título
                entity.Property(e => e.Titulo)
                    .IsRequired()
                    .HasMaxLength(200);
                
                // Configurar restricciones en el autor
                entity.Property(e => e.Autor)
                    .IsRequired()
                    .HasMaxLength(100);
                
                // Configurar restricciones en el género
                entity.Property(e => e.Genero)
                    .IsRequired()
                    .HasMaxLength(50);
            });

            // Configuración de la tabla Usuarios
            modelBuilder.Entity<Usuario>(entity =>
            {
                // Configurar el nombre de la tabla
                entity.ToTable("Usuarios");
                
                // Configurar la clave primaria
                entity.HasKey(e => e.Id);
                
                // Configurar que el Id se genere automáticamente
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                
                // Configurar restricciones en el nombre
                entity.Property(e => e.Nombre)
                    .IsRequired()
                    .HasMaxLength(100);
                
                // Configurar restricciones en la dirección
                entity.Property(e => e.Direccion)
                    .IsRequired()
                    .HasMaxLength(200);
                
                // Configurar restricciones en el teléfono
                entity.Property(e => e.NumeroTelefono)
                    .IsRequired()
                    .HasMaxLength(20);
            });

            // Configuración de la tabla Préstamos
            modelBuilder.Entity<Prestamo>(entity =>
            {
                // Configurar el nombre de la tabla
                entity.ToTable("Prestamos");
                
                // Configurar la clave primaria
                entity.HasKey(e => e.Id);
                
                // Configurar que el Id se genere automáticamente
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                
                // Configurar la relación con Libros (muchos préstamos pueden tener el mismo libro)
                entity.HasOne(e => e.Libro)
                    .WithMany()
                    .HasForeignKey(e => e.LibroId)
                    .OnDelete(DeleteBehavior.Cascade); // Si se elimina un libro, se eliminan sus préstamos
                
                // Configurar la relación con Usuarios (muchos préstamos pueden tener el mismo usuario)
                entity.HasOne(e => e.Usuario)
                    .WithMany()
                    .HasForeignKey(e => e.UsuarioId)
                    .OnDelete(DeleteBehavior.Cascade); // Si se elimina un usuario, se eliminan sus préstamos
                
                // Configurar restricciones en las fechas
                entity.Property(e => e.FechaInicio)
                    .IsRequired();
                
                entity.Property(e => e.FechaFin)
                    .IsRequired(false); // La fecha de fin puede ser null
            });
        }
    }
}