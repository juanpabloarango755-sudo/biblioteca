using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace bibliotecaa.Models
{
    /// <summary>
    /// Modelo que representa un préstamo de libro en el sistema de biblioteca
    /// Esta clase define la relación entre un usuario y un libro prestado
    /// </summary>
    public class Prestamo
    {
        /// <summary>
        /// Identificador único del préstamo (clave primaria)
        /// Se genera automáticamente por la base de datos
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Identificador del libro prestado (clave foránea)
        /// Referencia al libro que se está prestando
        /// </summary>
        [Required(ErrorMessage = "Debe seleccionar un libro")]
        public int LibroId { get; set; }

        /// <summary>
        /// Navegación al libro prestado
        /// Entity Framework usa esta propiedad para cargar los datos del libro relacionado
        /// </summary>
        [ForeignKey("LibroId")]
        public Libro Libro { get; set; } = new Libro();

        /// <summary>
        /// Identificador del usuario que toma prestado el libro (clave foránea)
        /// Referencia al usuario que está tomando prestado el libro
        /// </summary>
        [Required(ErrorMessage = "Debe seleccionar un usuario")]
        public int UsuarioId { get; set; }

        /// <summary>
        /// Navegación al usuario que toma prestado
        /// Entity Framework usa esta propiedad para cargar los datos del usuario relacionado
        /// </summary>
        [ForeignKey("UsuarioId")]
        public Usuario Usuario { get; set; } = new Usuario();

        /// <summary>
        /// Fecha en que se inició el préstamo
        /// Campo obligatorio que registra cuándo se prestó el libro
        /// </summary>
        [Required(ErrorMessage = "La fecha de inicio del préstamo es obligatoria")]
        [Display(Name = "Fecha de Inicio")]
        public DateTime FechaInicio { get; set; }

        /// <summary>
        /// Fecha en que se devolvió el libro (opcional)
        /// Si es null, significa que el libro aún no ha sido devuelto
        /// </summary>
        [Display(Name = "Fecha de Devolución")]
        public DateTime? FechaFin { get; set; }

        /// <summary>
        /// Propiedad calculada que indica si el préstamo está activo
        /// Retorna true si el libro aún no ha sido devuelto (FechaFin es null)
        /// </summary>
        [NotMapped] // No se mapea a la base de datos
        public bool EstaActivo => FechaFin == null;

        /// <summary>
        /// Propiedad calculada que indica si el préstamo está vencido
        /// Retorna true si han pasado más de 14 días desde la fecha de inicio
        /// </summary>
        [NotMapped] // No se mapea a la base de datos
        public bool EstaVencido => EstaActivo && DateTime.Now > FechaInicio.AddDays(14);
    }
}