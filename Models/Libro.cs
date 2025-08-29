using System.ComponentModel.DataAnnotations;

namespace bibliotecaa.Models
{
    /// <summary>
    /// Modelo que representa un libro en el sistema de biblioteca
    /// Esta clase define la estructura de datos para los libros
    /// </summary>
    public class Libro
    {
        /// <summary>
        /// Identificador único del libro (clave primaria)
        /// Se genera automáticamente por la base de datos
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Título del libro
        /// Campo obligatorio que no puede estar vacío
        /// </summary>
        [Required(ErrorMessage = "El título del libro es obligatorio")]
        public string Titulo { get; set; } = string.Empty;

        /// <summary>
        /// Nombre del autor del libro
        /// Campo obligatorio que no puede estar vacío
        /// </summary>
        [Required(ErrorMessage = "El nombre del autor es obligatorio")]
        public string Autor { get; set; } = string.Empty;

        /// <summary>
        /// Género literario del libro (ej: Ficción, Ciencia Ficción, etc.)
        /// Campo obligatorio que no puede estar vacío
        /// </summary>
        [Required(ErrorMessage = "El género del libro es obligatorio")]
        public string Genero { get; set; } = string.Empty;

        /// <summary>
        /// Año en que fue publicado el libro
        /// Campo obligatorio que debe ser un número entero
        /// </summary>
        [Required(ErrorMessage = "El año de publicación es obligatorio")]
        [Range(1000, 2024, ErrorMessage = "El año debe estar entre 1000 y 2024")]
        public int AnioPublicacion { get; set; }
    }
}