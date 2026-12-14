using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace api.Dtos
{
    public class UpdateCommentDto
    {
        // Se repite la estructura del CreateCommentDto, pero es importante
        // tener un DTO separado para las actualizaciones, ya que en el futuro
        // podríamos querer agregar validaciones o propiedades específicas para la actualización.
        
        [Required]
        [MinLength(5, ErrorMessage = "Content must be at least 5 characters long.")]
        [MaxLength(200, ErrorMessage = "Content cannot exceed 200 characters.")]
        public string Title { get; set; } = string.Empty;
        
        [Required]
        [MinLength(5, ErrorMessage = "Content must be at least 5 characters long.")]
        [MaxLength(200, ErrorMessage = "Content cannot exceed 200 characters.")]
        public string Content { get; set; } = string.Empty;
    }
}