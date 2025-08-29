using System.ComponentModel.DataAnnotations;

namespace bibliotecaa.Models
{
    /// <summary>
    /// Modelo que representa un usuario de la biblioteca
    /// Esta clase define la estructura de datos para los usuarios que pueden tomar prestados libros
    /// </summary>
    public class Usuario
    {
        /// <summary>
        /// Identificador único del usuario (clave primaria)
        /// Se genera automáticamente por la base de datos
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Nombre completo del usuario
        /// Campo obligatorio que no puede estar vacío
        /// </summary>
        [Required(ErrorMessage = "El nombre del usuario es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede tener más de 100 caracteres")]
        public string Nombre { get; set; } = string.Empty;

        /// <summary>
        /// Dirección física del usuario
        /// Campo obligatorio que no puede estar vacío
        /// </summary>
        [Required(ErrorMessage = "La dirección del usuario es obligatoria")]
        [StringLength(200, ErrorMessage = "La dirección no puede tener más de 200 caracteres")]
        public string Direccion { get; set; } = string.Empty;

        /// <summary>
        /// Número de teléfono del usuario
        /// Campo obligatorio que no puede estar vacío
        /// </summary>
        [Required(ErrorMessage = "El número de teléfono es obligatorio")]
        [Phone(ErrorMessage = "El formato del teléfono no es válido")]
        [StringLength(20, ErrorMessage = "El teléfono no puede tener más de 20 caracteres")]
        public string NumeroTelefono { get; set; } = string.Empty;
    }
}